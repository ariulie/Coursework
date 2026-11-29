using System;

namespace LibrarySystem.Models
{
    // Класс записи о выдаче экземпляра читателю
    public class Loan
    {
        // Поле для хранения ссылки на читателя
        private Reader _reader = null!;

        // Поле для хранения ссылки на экземпляр
        private Copy _copy = null!;

        // Поле для хранения ссылки на пункт выдачи
        private ServicePoint _servicePoint = null!;

        // Поле для хранения даты выдачи
        private DateOnly _issueDate;

        // Поле для хранения плановой даты возврата
        private DateOnly _dueDate;

        // Поле для хранения фактической даты возврата (null — если ещё не возвращён)
        private DateOnly? _returnDate;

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

        // Свойство экземпляра
        public Copy Copy
        {
            get { return _copy; }
            private set
            {
                if (value is null) throw new ArgumentException("Экземпляр не может быть пустым.");
                _copy = value;
            }
        }

        // Свойство пункта выдачи
        public ServicePoint ServicePoint
        {
            get { return _servicePoint; }
            private set
            {
                if (value is null) throw new ArgumentException("Пункт выдачи не может быть пустым.");
                _servicePoint = value;
            }
        }

        // Свойство даты выдачи
        public DateOnly IssueDate
        {
            get { return _issueDate; }
            private set { _issueDate = value; }
        }

        // Свойство плановой даты возврата
        public DateOnly DueDate
        {
            get { return _dueDate; }
            private set { _dueDate = value; }
        }

        // Свойство фактической даты возврата (null — если ещё не возвращён)
        public DateOnly? ReturnDate
        {
            get { return _returnDate; }
            private set { _returnDate = value; }
        }

        // Вычисляемое свойство: возвращён ли экземпляр (по наличию фактической даты возврата)
        public bool IsReturned => _returnDate.HasValue;

        // Конструктор: создаёт запись о выдаче и автоматически вычисляет плановую дату возврата
        public Loan(Reader reader, Copy copy, ServicePoint servicePoint, DateOnly issueDate)
        {
            Reader = reader;
            Copy = copy;
            ServicePoint = servicePoint;
            IssueDate = issueDate;
            DueDate = servicePoint.PointType == ServicePointType.ReadingRoom
                ? issueDate
                : issueDate.AddDays(copy.LoanPeriodDays);
            ReturnDate = null;
        }

        // Статический метод восстановления записи из файла
        public static Loan Restore(Reader reader, Copy copy, ServicePoint point,
                                   DateOnly issueDate, DateOnly dueDate, DateOnly? returnDate)
        {
            // Конструктор проверяет ссылки на null и создаёт объект в валидном состоянии
            Loan loan = new Loan(reader, copy, point, issueDate);

            // Проверки согласованности на случай повреждённого файла
            if (dueDate < issueDate)
                throw new ArgumentException("Плановая дата возврата в файле раньше даты выдачи.");
            if (returnDate.HasValue && returnDate.Value < issueDate)
                throw new ArgumentException("Дата возврата в файле раньше даты выдачи.");

            // Прямая запись в приватные поля: статический метод класса имеет к ним доступ
            loan._dueDate = dueDate;
            loan._returnDate = returnDate;
            return loan;
        }

        // Метод закрытия выдачи
        public void Close(DateOnly returnDate)
        {
            if (_returnDate.HasValue)
                throw new InvalidOperationException("Выдача уже закрыта и не может быть закрыта повторно.");
            if (returnDate < _issueDate)
                throw new ArgumentException("Дата возврата не может быть раньше даты выдачи.");
            _returnDate = returnDate;
        }

        // Метод продления срока выдачи (для абонементов)
        public void Extend(int days)
        {
            // Нельзя продлить выдачу из читального зала
            if (_servicePoint.PointType == ServicePointType.ReadingRoom)
                throw new InvalidOperationException("Выдачу в читальном зале продлить нельзя.");
            if (_returnDate.HasValue)
                throw new InvalidOperationException("Нельзя продлить срок возвращённой книги.");
            if (days <= 0)
                throw new ArgumentException("Срок продления должен быть положительным.");
            _dueDate = _dueDate.AddDays(days);
        }

        // Метод проверки, просрочена ли выдача на указанную дату
        public bool IsOverdue(DateOnly today)
        {
            return !_returnDate.HasValue && today > _dueDate;
        }

        // Метод вычисления числа дней просрочки (для расчёта штрафа)
        public int OverdueDays(DateOnly today)
        {
            DateOnly end = _returnDate ?? today;
            return end > _dueDate ? end.DayNumber - _dueDate.DayNumber : 0;
        }

        // Переопределение ToString для отображения информации о выдаче
        public override string ToString()
        {
            string status = IsReturned ? $"Возвращён: {ReturnDate!.Value:dd.MM.yyyy}" : $"Плановый возврат: {DueDate:dd.MM.yyyy}";
            return $"Читатель: {Reader.FullName} (Билет: {Reader.TicketNumber})\n" +
                   $"Экземпляр: {Copy.InventoryNumber}\n" +
                   $"Пункт: {ServicePoint}\n" +
                   $"Выдан: {IssueDate:dd.MM.yyyy}\n{status}";
        }
    }
}