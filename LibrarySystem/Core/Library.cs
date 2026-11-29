using System;
using System.Collections.Generic;
using System.Linq;
using LibrarySystem.Models;

namespace LibrarySystem.Core
{
    // Главный класс библиотеки — связывает читателей, каталог, журнал выдач, залы, пункты выдачи и заказы
    public class Library
    {
        // Ставка штрафа за один день просрочки (условная величина, задаётся администрацией)
        public const decimal FinePerDay = 10m;

        // Внутреннее хранилище залов-хранилищ
        private readonly Repository<StorageHall> _halls = new();

        // Внутреннее хранилище пунктов выдачи
        private readonly Repository<ServicePoint> _servicePoints = new();

        // Внутреннее хранилище заказов
        private readonly Repository<Order> _orders = new();

        // Регистрационный список читателей (только для чтения — замена объекта запрещена)
        public ReaderRegistry Readers { get; } = new();

        // Каталог произведений и экземпляров
        public Catalog Catalog { get; } = new();

        // Журнал выдач (записи не удаляются, история неизменяема)
        public LoanLog Loans { get; } = new();

        // Справочники значений для форм
        public Dictionaries Dictionaries { get; } = new();

        // Залы-хранилища

        // Метод добавления зала с проверкой уникальности номера
        public void AddHall(StorageHall hall)
        {
            if (hall is null)
                throw new ArgumentException("Зал не может быть пустым.");
            if (_halls.GetAll().Any(h => h.Number == hall.Number))
                throw new LibraryException($"Зал №{hall.Number} уже существует.");
            _halls.Add(hall);
        }

        // Метод удаления зала
        public void RemoveHall(StorageHall hall)
        {
            if (hall is null)
                throw new ArgumentException("Зал не может быть пустым.");
            if (Catalog.GetAllCopies().Any(c => c.Location.Room == hall.Number))
                throw new LibraryException($"Нельзя удалить зал №{hall.Number}: в нём хранятся экземпляры.");
            _halls.Remove(hall);
        }

        // Метод получения всех залов
        public List<StorageHall> GetAllHalls()
        {
            return _halls.GetAll();
        }

        // Метод поиска зала по номеру 
        public StorageHall? FindHallByNumber(int number)
        {
            return _halls.Find(h => h.Number == number);
        }

        // Пункты выдачи

        // Метод добавления пункта выдачи с проверкой уникальности названия (без учёта регистра)
        public void AddServicePoint(ServicePoint point)
        {
            if (point is null)
                throw new ArgumentException("Пункт выдачи не может быть пустым.");
            if (_servicePoints.GetAll().Any(p => string.Equals(p.Name, point.Name, StringComparison.OrdinalIgnoreCase)))
                throw new LibraryException($"Пункт выдачи \"{point.Name}\" уже существует.");
            _servicePoints.Add(point);
        }

        // Метод удаления пункта выдачи
        public void RemoveServicePoint(ServicePoint point)
        {
            if (point is null)
                throw new ArgumentException("Пункт выдачи не может быть пустым.");
            if (Loans.GetAll().Any(l => l.ServicePoint == point))
                throw new LibraryException($"Нельзя удалить пункт \"{point.Name}\": через него оформлены выдачи.");
            _servicePoints.Remove(point);
        }

        // Метод получения всех пунктов выдачи
        public List<ServicePoint> GetAllServicePoints()
        {
            return _servicePoints.GetAll();
        }

        // Метод регистрации читателя 
        public void AddReader(Reader reader)
        {
            Readers.Add(reader);
        }

        // Метод добавления произведения
        public void AddWork(Work work)
        {
            Catalog.AddWork(work);
        }

        // Экземпляры и произведения

        // Метод добавления экземпляра
        public void AddCopy(Copy copy)
        {
            if (copy is null)
                throw new ArgumentException("Экземпляр не может быть пустым.");
            StorageHall? hall = FindHallByNumber(copy.Location.Room);
            if (hall is null)
                throw new LibraryException($"Зал №{copy.Location.Room} не существует. Сначала добавьте зал.");
            if (!hall.Contains(copy.Location))
                throw new LibraryException($"Место хранения не входит в зал №{hall.Number}: доступно стеллажей — {hall.RacksCount}, полок — {hall.ShelvesCount}.");
            Catalog.AddCopy(copy);
        }

        // Метод удаления экземпляра
        public void RemoveCopy(Copy copy)
        {
            if (copy is null)
                throw new ArgumentException("Экземпляр не может быть пустым.");
            if (Loans.HasLoans(copy))
                throw new LibraryException("Нельзя удалить экземпляр: по нему есть записи в журнале выдач (история неизменяема).");
            Catalog.RemoveCopy(copy);
        }

        // Метод удаления произведения
        public void RemoveWork(Work work)
        {
            if (work is null)
                throw new ArgumentException("Произведение не может быть пустым.");
            Catalog.RemoveWork(work);
        }

        // Читатели

        // Метод удаления читателя
        public void RemoveReader(Reader reader)
        {
            if (reader is null)
                throw new ArgumentException("Читатель не может быть пустым.");
            if (Loans.HasLoans(reader))
                throw new LibraryException("Нельзя удалить читателя: за ним числятся выдачи.");
            Readers.Remove(reader);
        }

        // Выдача и возврат

        // Метод выдачи экземпляра читателю через пункт выдачи

        public Loan IssueBook(Reader reader, Copy copy, ServicePoint point, DateOnly date)
        {
            if (reader is null || copy is null || point is null)
                throw new ArgumentException("Читатель, экземпляр и пункт выдачи обязательны.");

            // Проверки существования объектов в системе
            if (!Readers.GetAll().Contains(reader))
                throw new LibraryException("Читатель не зарегистрирован в библиотеке.");
            if (!Catalog.GetAllCopies().Contains(copy))
                throw new LibraryException("Экземпляр отсутствует в каталоге.");
            if (!_servicePoints.GetAll().Contains(point))
                throw new LibraryException("Пункт выдачи не зарегистрирован в библиотеке.");
            if (date > DateOnly.FromDateTime(DateTime.Today))
                throw new LibraryException("Дата выдачи не может быть в будущем.");

            // Проверки состояния читателя
            if (reader.IsBlocked())
                throw new LibraryException($"Читатель заблокирован до {reader.BanUntil:dd.MM.yyyy}.");
            if (reader.FineAmount > 0)
                throw new LibraryException($"У читателя непогашенный штраф: {reader.FineAmount} руб. Выдача невозможна до оплаты.");

            // Проверка доступности экземпляра
            if (!copy.IsAvailable)
                throw new LibraryException("Экземпляр уже выдан другому читателю.");

            // Проверки правил абонемента (для читального зала ограничений на дом нет)
            if (point.PointType == ServicePointType.Lending)
            {
                if (copy.OnlyReadingRoom)
                    throw new LibraryException("Этот экземпляр выдаётся только в читальном зале.");
                if (!reader.TakeHomeAllowed)
                    throw new LibraryException("Данной категории читателей выдача на дом запрещена (только читальный зал).");
            }

            // Создаём запись
            Loan loan = new Loan(reader, copy, point, date);
            copy.MarkIssued();
            Loans.Add(loan);
            return loan;
        }

        // Метод возврата книги
        public decimal ReturnBook(Loan loan, DateOnly date)
        {
            if (loan is null)
                throw new ArgumentException("Запись о выдаче не может быть пустой.");
            if (!Loans.GetAll().Contains(loan))
                throw new LibraryException("Запись отсутствует в журнале выдач.");
            if (date > DateOnly.FromDateTime(DateTime.Today))
                throw new LibraryException("Дата возврата не может быть в будущем.");

            // Close бросит исключение при повторном возврате или раньше выдачи
            loan.Close(date);
            loan.Copy.MarkReturned();

            // Штраф за просрочку по требованию задания
            int overdueDays = loan.OverdueDays(date);
            decimal fine = overdueDays * FinePerDay;
            if (fine > 0)
                loan.Reader.ApplyFine(fine);
            return fine;
        }

        // Заказы (бронь произведения из собственного каталога)

        // Метод создания заказа на произведение
        public Order CreateOrder(Reader reader, Work work)
        {
            if (reader is null || work is null)
                throw new ArgumentException("Читатель и произведение обязательны.");
            if (!Readers.GetAll().Contains(reader))
                throw new LibraryException("Читатель не зарегистрирован в библиотеке.");
            if (!Catalog.GetAllWorks().Contains(work))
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
        public void FulfillOrder(Order order)
        {
            if (order is null)
                throw new ArgumentException("Заказ не может быть пустым.");
            if (!_orders.GetAll().Contains(order))
                throw new LibraryException("Заказ не найден.");
            order.Fulfill();
        }

        // Метод отмены заказа
        public void CancelOrder(Order order)
        {
            if (order is null)
                throw new ArgumentException("Заказ не может быть пустым.");
            if (!_orders.GetAll().Contains(order))
                throw new LibraryException("Заказ не найден.");
            order.Cancel();
        }
        // Метод добавления восстановленного из файла заказа
        internal void AddRestoredOrder(Order order)
        {
            if (order is null)
                throw new ArgumentException("Заказ не может быть пустым.");
            _orders.Add(order);
        }

        // Метод получения всех заказов
        public List<Order> GetAllOrders()
        {
            return _orders.GetAll();
        }

        // Метод получения заказов, ожидающих выполнения
        public List<Order> GetPendingOrders()
        {
            return _orders.FindAll(o => o.Status == OrderStatus.Pending);
        }
    }
}