using System;
using System.Collections.Generic;
using System.Linq;
using LibrarySystem.Models;

namespace LibrarySystem.Core
{
    // Класс журнала выдач
    // Хранит все записи о выдачах и предоставляет методы для работы с ними
    public class LoanLog
    {
        // Внутреннее хранилище выдач
        private readonly Repository<Loan> _repository = new();

        // Метод добавления записи о выдаче
        public void Add(Loan loan)
        {
            if (loan is null)
                throw new ArgumentException("Запись о выдаче не может быть пустой.");
            _repository.Add(loan);
        }

        // Метод получения всех выдач
        public List<Loan> GetAll()
        {
            return _repository.GetAll();
        }

        // Метод получения всех выдач конкретного читателя
        public List<Loan> GetByReader(Reader reader)
        {
            if (reader is null)
                throw new ArgumentException("Читатель не может быть пустым.");
            return _repository.FindAll(l => l.Reader == reader);
        }

        // Метод получения всех выдач конкретного экземпляра
        public List<Loan> GetByCopy(Copy copy)
        {
            if (copy is null)
                throw new ArgumentException("Экземпляр не может быть пустым.");
            return _repository.FindAll(l => l.Copy == copy);
        }

        // Метод получения всех активных (невозвращённых) выдач
        public List<Loan> GetActive()
        {
            return _repository.FindAll(l => !l.IsReturned);
        }

        // Метод поиска активной выдачи для конкретного читателя и экземпляра
        // Возвращает null, если активной выдачи нет
        public Loan? FindActive(Reader reader, Copy copy)
        {
            if (reader is null)
                throw new ArgumentException("Читатель не может быть пустым.");
            if (copy is null)
                throw new ArgumentException("Экземпляр не может быть пустым.");
            return _repository.Find(l => l.Reader == reader && l.Copy == copy && !l.IsReturned);
        }

        // Метод поиска активной выдачи по экземпляру (без указания читателя)
        // Используется при возврате, когда выбран только экземпляр
        public Loan? FindActiveByCopy(Copy copy)
        {
            if (copy is null)
                throw new ArgumentException("Экземпляр не может быть пустым.");
            return _repository.Find(l => l.Copy == copy && !l.IsReturned);
        }

        // Метод получения активных выдач конкретного читателя
        // Используется для вкладки "Книги на руках"
        public List<Loan> GetActiveByReader(Reader reader)
        {
            if (reader is null)
                throw new ArgumentException("Читатель не может быть пустым.");
            return _repository.FindAll(l => l.Reader == reader && !l.IsReturned);
        }

        // Метод получения всех просроченных выдач на указанную дату
        public List<Loan> GetOverdue(DateOnly today)
        {
            return _repository.FindAll(l => l.IsOverdue(today));
        }

        // Метод проверки, есть ли у читателя хоть одна выдача (включая возвращённые)
        // Используется для запрета удаления читателя с историей выдач
        public bool HasLoans(Reader reader)
        {
            if (reader is null)
                throw new ArgumentException("Читатель не может быть пустым.");
            return _repository.GetAll().Any(l => l.Reader == reader);
        }

        // Метод проверки, есть ли хоть одна выдача у экземпляра (включая возвращённые)
        // Используется для запрета удаления экземпляра с историей выдач
        public bool HasLoans(Copy copy)
        {
            if (copy is null)
                throw new ArgumentException("Экземпляр не может быть пустым.");
            return _repository.GetAll().Any(l => l.Copy == copy);
        }

        // Метод очистки журнала (используется при загрузке из файла)
        public void Clear()
        {
            _repository.Clear();
        }

        // Свойство количества выдач
        public int Count => _repository.Count;
    }
}