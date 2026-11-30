using System;
using System.Collections.Generic;
using System.Linq;
using LibrarySystem.Models;
namespace LibrarySystem.Core
{
    // Класс книги заказов (брони произведений из собственного каталога)
    public class OrderBook
    {
        // Внутреннее хранилище заказов
        private readonly Repository<Order> _orders = new();

        // Реестр читателей и каталог нужны для проверки существования объектов
        private readonly ReaderRegistry _readers;
        private readonly Catalog _catalog;

        // Конструктор: принимает реестр читателей и каталог
        public OrderBook(ReaderRegistry readers, Catalog catalog)
        {
            _readers = readers ?? throw new ArgumentException("Реестр читателей не может быть пустым.");
            _catalog = catalog ?? throw new ArgumentException("Каталог не может быть пустым.");
        }

        // Метод создания заказа на произведение
        public Order Create(Reader reader, Work work)
        {
            if (reader is null || work is null)
                throw new ArgumentException("Читатель и произведение обязательны.");
            if (!_readers.GetAll().Contains(reader))
                throw new LibraryException("Читатель не зарегистрирован в библиотеке.");
            if (!_catalog.GetAllWorks().Contains(work))
                throw new LibraryException("Произведение отсутствует в каталоге.");
            if (reader.IsBlocked())
                throw new LibraryException($"Читатель заблокирован до {reader.BanUntil:dd.MM.yyyy}.");
            if (_orders.GetAll().Any(o => o.Reader == reader && o.Work == work && o.Status == OrderStatus.Pending))
                throw new LibraryException("У читателя уже есть активный заказ на это произведение.");
            Order order = new Order(reader, work, DateOnly.FromDateTime(DateTime.Today));
            _orders.Add(order);
            return order;
        }

        // Метод выполнения заказа
        public void Fulfill(Order order)
        {
            if (order is null)
                throw new ArgumentException("Заказ не может быть пустым.");
            if (!_orders.GetAll().Contains(order))
                throw new LibraryException("Заказ не найден.");
            order.Fulfill();
        }

        // Метод отмены заказа
        public void Cancel(Order order)
        {
            if (order is null)
                throw new ArgumentException("Заказ не может быть пустым.");
            if (!_orders.GetAll().Contains(order))
                throw new LibraryException("Заказ не найден.");
            order.Cancel();
        }

        // Метод добавления восстановленного из файла заказа
        internal void AddRestored(Order order)
        {
            if (order is null)
                throw new ArgumentException("Заказ не может быть пустым.");
            _orders.Add(order);
        }

        // Метод получения всех заказов
        public List<Order> GetAll()
        {
            return _orders.GetAll();
        }

        // Метод получения заказов, ожидающих выполнения
        public List<Order> GetPending()
        {
            return _orders.FindAll(o => o.Status == OrderStatus.Pending);
        }
    }
}
