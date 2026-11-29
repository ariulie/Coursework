using System;
using System.Collections.Generic;
using System.Linq;

namespace LibrarySystem.Core
{
    // Шаблонный класс хранилища для коллекций объектов
    public class Repository<T> where T : class
    {
        // Внутренний список для хранения объектов
        private readonly List<T> _items = new();

        // Метод добавления объекта в хранилище
        public void Add(T item)
        {
            if (item is null)
                throw new ArgumentException("Объект не может быть пустым.");
            _items.Add(item);
        }

        // Метод удаления объекта из хранилища
        public void Remove(T item)
        {
            if (item is null)
                throw new ArgumentException("Объект не может быть пустым.");
            if (!_items.Remove(item))
                throw new LibraryException("Объект не найден в хранилище.");
        }

        // Метод получения копии списка всех объектов
        public List<T> GetAll()
        {
            return new List<T>(_items);
        }

        // Метод поиска первого объекта по условию
        public T? Find(Func<T, bool> predicate)
        {
            if (predicate is null)
                throw new ArgumentException("Условие поиска не может быть пустым.");
            return _items.FirstOrDefault(predicate);
        }

        // Метод поиска всех объектов по условию
        public List<T> FindAll(Func<T, bool> predicate)
        {
            if (predicate is null)
                throw new ArgumentException("Условие поиска не может быть пустым.");
            return _items.Where(predicate).ToList();
        }

        // Метод очистки хранилища
        public void Clear()
        {
            _items.Clear();
        }

        // Свойство количества объектов в хранилище
        public int Count => _items.Count;
    }
}