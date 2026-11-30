using System;

namespace LibrarySystem.Models
{
    // Класс заказа (брони) фиксирует предварительный запрос читателя на определённое произведение
    public class Order
    {
        // Поле для хранения ссылки на читателя, оформившего заказ
        private Reader _reader = null!;

        // Поле для хранения ссылки на запрашиваемое произведение
        private Work _work = null!;

        // Поле для хранения даты оформления заказа
        private DateOnly _orderDate;

        // Поле для хранения текущего статуса заказа
        private OrderStatus _status;

        // Свойство читателя 
        public Reader Reader
        {
            get { return _reader; }
            private set
            {
                if (value is null) throw new ArgumentException("Читатель не может быть пустым.");
                _reader = value;
            }
        }

        // Свойство произведения 
        public Work Work
        {
            get { return _work; }
            private set
            {
                if (value is null) throw new ArgumentException("Произведение не может быть пустым.");
                _work = value;
            }
        }

        // Свойство даты оформления заказа 
        public DateOnly OrderDate
        {
            get { return _orderDate; }
            private set
            {
                if (value > DateOnly.FromDateTime(DateTime.Today))
                    throw new ArgumentException("Дата заказа не может быть в будущем.");
                _orderDate = value;
            }
        }

        // Свойство статуса заказа (ожидает, выполнен или отменён)
        public OrderStatus Status
        {
            get { return _status; }
            private set
            {
                if (!Enum.IsDefined(typeof(OrderStatus), value))
                    throw new ArgumentException("Недопустимый статус заказа.");
                _status = value;
            }
        }

        // Свойство русского названия статуса заказа 
        public string StatusName => _status switch
        {
            OrderStatus.Pending => "Ожидает",
            OrderStatus.Fulfilled => "Выполнен",
            OrderStatus.Cancelled => "Отменён",
            _ => "Неизвестно"
        };

        // Конструктор: создаёт новый заказ со статусом "Ожидает выполнения"
        public Order(Reader reader, Work work, DateOnly orderDate)
        {
            Reader = reader;
            Work = work;
            OrderDate = orderDate;
            Status = OrderStatus.Pending;
        }

        // Статический метод восстановления заказа из файла с сохранённым статусом
        public static Order Restore(Reader reader, Work work, DateOnly orderDate, OrderStatus status)
        {
            Order order = new Order(reader, work, orderDate);
            order.Status = status; // приватный сеттер проверит допустимость значения enum
            return order;
        }

        // Метод выполнения заказа (переводит статус в "Выполнен")
        public void Fulfill()
        {
            if (_status != OrderStatus.Pending)
                throw new InvalidOperationException("Выполнить можно только заказ, ожидающий обработки.");
            _status = OrderStatus.Fulfilled;
        }

        // Метод отмены заказа (переводит статус в "Отменён")
        public void Cancel()
        {
            if (_status != OrderStatus.Pending)
                throw new InvalidOperationException("Отменить можно только заказ, ожидающий обработки.");
            _status = OrderStatus.Cancelled;
        }

        // Переопределение ToString для удобного отображения информации о заказе
        public override string ToString()
        {
            return $"Заказ от {OrderDate:dd.MM.yyyy}\n" +
                   $"Читатель: {Reader.FullName} (Билет: {Reader.TicketNumber})\n" +
                   $"Произведение: {Work.Title} (Шифр: {Work.Cipher})\n" +
                   $"Статус: {StatusName}";
        }
    }
}