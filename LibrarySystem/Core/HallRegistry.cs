using System;
using System.Collections.Generic;
using System.Linq;
using LibrarySystem.Models;
namespace LibrarySystem.Core
{
    // Класс реестра залов-хранилищ
    public class HallRegistry
    {
        // Внутреннее хранилище залов
        private readonly Repository<StorageHall> _halls = new();

        // Каталог нужен для проверки, что в удаляемом зале нет экземпляров
        private readonly Catalog _catalog;

        // Конструктор: принимает каталог
        public HallRegistry(Catalog catalog)
        {
            _catalog = catalog ?? throw new ArgumentException("Каталог не может быть пустым.");
        }

        // Метод добавления зала с проверкой уникальности номера
        public void Add(StorageHall hall)
        {
            if (hall is null)
                throw new ArgumentException("Зал не может быть пустым.");
            if (_halls.GetAll().Any(h => h.Number == hall.Number))
                throw new LibraryException($"Зал №{hall.Number} уже существует.");
            _halls.Add(hall);
        }

        // Метод удаления зала
        public void Remove(StorageHall hall)
        {
            if (hall is null)
                throw new ArgumentException("Зал не может быть пустым.");
            if (_catalog.GetAllCopies().Any(c => c.Location.Room == hall.Number))
                throw new LibraryException($"Нельзя удалить зал №{hall.Number}: в нём хранятся экземпляры.");
            _halls.Remove(hall);
        }

        // Метод получения всех залов
        public List<StorageHall> GetAll()
        {
            return _halls.GetAll();
        }

        // Метод поиска зала по номеру
        public StorageHall? FindByNumber(int number)
        {
            return _halls.Find(h => h.Number == number);
        }
    }
}
