using System;
using System.Collections.Generic;
using System.Linq;
using LibrarySystem.Models;

namespace LibrarySystem.Core
{
    // Класс каталога библиотеки
    public class Catalog
    {
        // Хранилище произведений
        private readonly Repository<Work> _works = new();

        // Хранилище экземпляров
        private readonly Repository<Copy> _copies = new();

        // Метод добавления произведения с проверкой уникальности шифра
        public void AddWork(Work work)
        {
            if (work is null)
                throw new ArgumentException("Произведение не может быть пустым.");
            if (IsCipherTaken(work.Cipher))
                throw new LibraryException($"Произведение с шифром \"{work.Cipher}\" уже существует.");
            _works.Add(work);
        }

        // Метод удаления произведения
        public void RemoveWork(Work work)
        {
            if (work is null)
                throw new ArgumentException("Произведение не может быть пустым.");
            if (GetCopies(work).Count > 0)
                throw new LibraryException("Нельзя удалить произведение, у которого есть экземпляры. Сначала удалите все экземпляры.");
            _works.Remove(work);
        }

        // Метод добавления экземпляра с проверками
        public void AddCopy(Copy copy)
        {
            if (copy is null)
                throw new ArgumentException("Экземпляр не может быть пустым.");
            if (IsInventoryNumberTaken(copy.InventoryNumber))
                throw new LibraryException($"Экземпляр с инвентарным номером \"{copy.InventoryNumber}\" уже существует.");
            if (!_works.GetAll().Contains(copy.Work))
                throw new LibraryException("Произведение не найдено в каталоге.");
            _copies.Add(copy);
        }

        // Метод удаления экземпляра
        public void RemoveCopy(Copy copy)
        {
            if (copy is null)
                throw new ArgumentException("Экземпляр не может быть пустым.");
            if (!copy.IsAvailable)
                throw new LibraryException("Нельзя удалить экземпляр, который выдан. Сначала верните книгу.");
            _copies.Remove(copy);
        }

        // Метод поиска экземпляра по инвентарному номеру (без учёта регистра)
        public Copy? FindByInventoryNumber(string number)
        {
            if (string.IsNullOrWhiteSpace(number))
                throw new ArgumentException("Инвентарный номер не может быть пустым.");
            number = number.Trim();
            return _copies.Find(c => string.Equals(c.InventoryNumber, number, StringComparison.OrdinalIgnoreCase));
        }

        // Метод поиска произведения по шифру
        public Work? FindByCipher(string cipher)
        {
            if (string.IsNullOrWhiteSpace(cipher))
                throw new ArgumentException("Шифр не может быть пустым.");
            cipher = cipher.Trim();
            return _works.Find(w => string.Equals(w.Cipher, cipher, StringComparison.OrdinalIgnoreCase));
        }

        // Метод поиска произведений по части названия (без учёта регистра)
        public List<Work> SearchByTitle(string query)
        {
            if (string.IsNullOrWhiteSpace(query))
                throw new ArgumentException("Поисковый запрос не может быть пустым.");
            query = query.Trim();
            return _works.FindAll(w => w.Title.Contains(query, StringComparison.OrdinalIgnoreCase));
        }

        // Общий метод поиска по части шифра или названия (без учёта регистра)
        public List<Work> Search(string query)
        {
            if (string.IsNullOrWhiteSpace(query))
                return _works.GetAll();
            query = query.Trim();
            return _works.FindAll(w =>
                w.Cipher.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                w.Title.Contains(query, StringComparison.OrdinalIgnoreCase));
        }

        // Метод получения всех экземпляров конкретного произведения
        public List<Copy> GetCopies(Work work)
        {
            if (work is null)
                throw new ArgumentException("Произведение не может быть пустым.");
            return _copies.FindAll(c => c.Work == work);
        }

        // Метод получения общего количества экземпляров произведения
        public int TotalCopies(Work work)
        {
            return GetCopies(work).Count;
        }

        // Метод получения количества доступных экземпляров произведения
        public int AvailableCopies(Work work)
        {
            return GetCopies(work).Count(c => c.IsAvailable);
        }

        // Метод проверки, занят ли шифр
        public bool IsCipherTaken(string cipher, Work? except = null)
        {
            if (string.IsNullOrWhiteSpace(cipher))
                throw new ArgumentException("Шифр не может быть пустым.");
            cipher = cipher.Trim();
            return _works.GetAll().Any(w => string.Equals(w.Cipher, cipher, StringComparison.OrdinalIgnoreCase) && w != except);
        }

        // Метод проверки, занят ли инвентарный номер
        public bool IsInventoryNumberTaken(string number, Copy? except = null)
        {
            if (string.IsNullOrWhiteSpace(number))
                throw new ArgumentException("Инвентарный номер не может быть пустым.");
            number = number.Trim();
            return _copies.GetAll().Any(c => string.Equals(c.InventoryNumber, number, StringComparison.OrdinalIgnoreCase) && c != except);
        }

        // Метод получения всех произведений
        public List<Work> GetAllWorks()
        {
            return _works.GetAll();
        }

        // Метод получения всех экземпляров
        public List<Copy> GetAllCopies()
        {
            return _copies.GetAll();
        }

        // Метод очистки каталога
        public void Clear()
        {
            _works.Clear();
            _copies.Clear();
        }

        // Свойство количества произведений
        public int WorksCount => _works.Count;

        // Свойство количества экземпляров
        public int CopiesCount => _copies.Count;
    }
}