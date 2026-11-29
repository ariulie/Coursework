using System;
using System.Collections.Generic;
using System.Linq;
using LibrarySystem.Models;

namespace LibrarySystem.Core
{
    // Класс регистрационного списка читателей
    // Использует композицию: внутри хранит Repository<Reader> и добавляет бизнес-логику
    public class ReaderRegistry
    {
        // Внутреннее хранилище читателей
        private readonly Repository<Reader> _repository = new();

        // Метод добавления читателя с проверкой уникальности номера билета
        // Бросает LibraryException, если билет уже существует
        public void Add(Reader reader)
        {
            if (reader is null)
                throw new ArgumentException("Читатель не может быть пустым.");
            if (IsTicketTaken(reader.TicketNumber))
                throw new LibraryException($"Читатель с номером билета \"{reader.TicketNumber}\" уже существует.");
            _repository.Add(reader);
        }

        // Метод удаления читателя
        // Бросает LibraryException, если читатель не найден
        public void Remove(Reader reader)
        {
            if (reader is null)
                throw new ArgumentException("Читатель не может быть пустым.");
            _repository.Remove(reader);
        }

        // Метод поиска читателя по номеру билета
        // Возвращает null, если читатель не найден
        public Reader? FindByTicket(string ticketNumber)
        {
            if (string.IsNullOrWhiteSpace(ticketNumber))
                throw new ArgumentException("Номер билета не может быть пустым.");
            return _repository.Find(r => r.TicketNumber == ticketNumber.Trim());
        }

        // Метод поиска читателей по части ФИО или номеру билета (без учёта регистра)
        // Возвращает список всех совпадений; пустой запрос возвращает всех
        public List<Reader> Search(string query)
        {
            if (string.IsNullOrWhiteSpace(query))
                return _repository.GetAll();
            query = query.Trim();
            return _repository.FindAll(r =>
                r.FullName.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                r.TicketNumber.Contains(query, StringComparison.OrdinalIgnoreCase));
        }

        // Метод проверки, занят ли номер билета
        // Параметр except позволяет исключить конкретного читателя (для редактирования)
        // Если except не null, метод проверяет, не занят ли билет кем-то другим
        public bool IsTicketTaken(string ticketNumber, Reader? except = null)
        {
            if (string.IsNullOrWhiteSpace(ticketNumber))
                throw new ArgumentException("Номер билета не может быть пустым.");
            ticketNumber = ticketNumber.Trim();
            return _repository.GetAll().Any(r =>
                r.TicketNumber == ticketNumber && r != except);
        }

        // Метод получения всех читателей
        public List<Reader> GetAll()
        {
            return _repository.GetAll();
        }

        // Метод очистки списка (используется при загрузке из файла)
        public void Clear()
        {
            _repository.Clear();
        }

        // Свойство количества читателей
        public int Count => _repository.Count;
    }
}