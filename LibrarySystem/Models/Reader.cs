using System;
using System.Linq;

namespace LibrarySystem.Models
{
    // Абстрактный базовый класс для всех категорий читателей библиотеки
    public abstract class Reader
    {
        // Поле для хранения категории читателя
        private ReaderCategory _category;

        // Поля для хранения ФИО
        private string _name = "";
        private string _surname = "";
        private string _patronymic = "";

        // Поле для хранения уникального номера читательского билета
        private string _ticketNumber = "";

        // Поля для хранения дат регистрации и перерегистрации
        private DateOnly _regDay;
        private DateOnly? _reregDay;

        // Поля для учёта нарушений (штрафы и блокировки)
        private DateOnly? _banUntil;
        private decimal _fineAmount;

        // Свойство категории читателя 
        public ReaderCategory Category
        {
            get { return _category; }
            protected set
            {
                if (!Enum.IsDefined(typeof(ReaderCategory), value))
                    throw new ArgumentException("Недопустимое значение для категории читателя.", nameof(value));
                _category = value;
            }
        }

        // Свойство имени с валидацией (только буквы и дефис, минимум 2 символа)
        public string Name
        {
            get { return _name; }
            set
            {
                value = value?.Trim() ?? "";
                if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException("Имя является обязательным полем.", nameof(value));
                if (value.Length < 2) throw new ArgumentException("Имя должно быть не короче 2 символов.", nameof(value));
                if (!IsValidName(value)) throw new ArgumentException("Имя содержит недопустимые символы (разрешены только буквы и дефис).", nameof(value));
                _name = value;
            }
        }

        // Свойство фамилии с аналогичной валидацией
        public string Surname
        {
            get { return _surname; }
            set
            {
                value = value?.Trim() ?? "";
                if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException("Фамилия является обязательным полем.", nameof(value));
                if (value.Length < 2) throw new ArgumentException("Фамилия должна быть не короче 2 символов.", nameof(value));
                if (!IsValidName(value)) throw new ArgumentException("Фамилия содержит недопустимые символы.", nameof(value));
                _surname = value;
            }
        }

        // Свойство отчества (необязательное поле, но с той же валидацией, если указано)
        public string Patronymic
        {
            get { return _patronymic; }
            set
            {
                value = value?.Trim() ?? "";
                if (!string.IsNullOrWhiteSpace(value) && !IsValidName(value))
                    throw new ArgumentException("Отчество содержит недопустимые символы.", nameof(value));
                _patronymic = value;
            }
        }

        // Свойство номера билета (только цифры)
        public string TicketNumber
        {
            get { return _ticketNumber; }
            set
            {
                if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException("Номер билета не может быть пустым.", nameof(value));
                value = value.Trim();
                if (!value.All(char.IsDigit)) throw new ArgumentException("Номер билета должен содержать только цифры.", nameof(value));
                _ticketNumber = value;
            }
        }

        // Свойство даты регистрации (не может быть в будущем или раньше 2000 года)
        public DateOnly RegDay
        {
            get { return _regDay; }
            set
            {
                if (value > DateOnly.FromDateTime(DateTime.Today)) throw new ArgumentOutOfRangeException(nameof(value), "Дата регистрации не может быть в будущем.");
                if (value < new DateOnly(2000, 1, 1)) throw new ArgumentOutOfRangeException(nameof(value), "Дата регистрации не может быть раньше 2000 года.");
                _regDay = value;
            }
        }

        // Свойство даты перерегистрации (должна быть позже даты регистрации)
        public DateOnly? ReregDay
        {
            get { return _reregDay; }
            set
            {
                if (value is not null)
                {
                    if (value > DateOnly.FromDateTime(DateTime.Today)) throw new ArgumentOutOfRangeException(nameof(value), "Дата перерегистрации не может быть в будущем.");
                    if (value < new DateOnly(2000, 1, 1)) throw new ArgumentOutOfRangeException(nameof(value), "Дата перерегистрации не может быть раньше 2000 года.");
                    if (value < RegDay) throw new ArgumentOutOfRangeException(nameof(value), "Дата перерегистрации не может быть раньше даты регистрации.");
                }
                _reregDay = value;
            }
        }

        // Свойство даты окончания блокировки (может быть null — блокировки нет)
        public DateOnly? BanUntil
        {
            get { return _banUntil; }
            set { _banUntil = value; }
        }

        // Свойство суммы задолженности по штрафам
        public decimal FineAmount
        {
            get { return _fineAmount; }
            set
            {
                if (value < 0) throw new ArgumentOutOfRangeException(nameof(value), "Сумма штрафа не может быть отрицательной.");
                _fineAmount = value;
            }
        }

        // Свойство полного ФИО (для отображения в таблицах и списках)
        public string FullName => $"{_surname} {_name}{(string.IsNullOrEmpty(_patronymic) ? "" : " " + _patronymic)}".Trim();

        // Свойство русского названия категории (для отображения в таблицах)
        public string CategoryName => Category switch
        {
            ReaderCategory.Student => "Студент",
            ReaderCategory.PreparatoryStudent => "Студент (ПО/ФПК)",
            ReaderCategory.Postgraduate => "Аспирант",
            ReaderCategory.AcademicStaff => "ППС",
            ReaderCategory.Employee => "Сотрудник",
            _ => "Неизвестная категория"
        };

        // Виртуальное свойство: разрешена ли выдача на дом (переопределяется в наследниках)
        public virtual bool TakeHomeAllowed => true;

        // Конструктор с параметрами (инициализирует свойства, запуская их валидацию)
        protected Reader(ReaderCategory category, string name, string surname, string patronymic,
                         string ticketNumber, DateOnly regDay, DateOnly? reregDay = null)
        {
            Category = category;
            Name = name;
            Surname = surname;
            Patronymic = patronymic;
            TicketNumber = ticketNumber;
            RegDay = regDay;
            ReregDay = reregDay;
            FineAmount = 0m;
        }

        // Статический метод валидации ФИО: разрешает только буквы (любого алфавита) и дефис
        private static bool IsValidName(string value)
        {
            return value.All(c => char.IsLetter(c) || c == '-');
        }

        // Статический метод валидации для факультетов, кафедр, должностей и отделов
        protected static bool IsValidText(string value)
        {
            return value.All(c => char.IsLetterOrDigit(c) || c == ' ' || c == '-' ||
                                  c == '.' || c == ',' || c == '(' || c == ')' ||
                                  c == '"' || c == '№');
        }

        // Универсальный метод валидации обязательного текстового поля
        protected static string ValidateRequiredText(string value, string fieldName)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException($"{fieldName} является обязательным полем.", nameof(value));
            value = value.Trim();
            if (value.Length < 2)
                throw new ArgumentException($"{fieldName} слишком короткое (минимум 2 символа).", nameof(value));
            if (!IsValidText(value))
                throw new ArgumentException($"{fieldName} содержит недопустимые символы.", nameof(value));
            return value;
        }
        // Валидация необязательного текстового поля
        protected static string ValidateOptionalText(string? value, string fieldName)
        {
            if (string.IsNullOrWhiteSpace(value)) return "";
            value = value.Trim();
            if (!IsValidText(value))
                throw new ArgumentException($"{fieldName} содержит недопустимые символы.", nameof(value));
            return value;
        }

        // Метод проверки, заблокирован ли читатель на текущую дату
        public bool IsBlocked()
        {
            return _banUntil.HasValue && _banUntil.Value >= DateOnly.FromDateTime(DateTime.Today);
        }

        // Метод наложения блокировки на указанное количество месяцев (от 1 до 6 по заданию)
        public void ApplyBan(int months)
        {
            if (months < 1 || months > 6)
                throw new ArgumentOutOfRangeException(nameof(months), "Срок блокировки должен быть от 1 до 6 месяцев.");
            BanUntil = DateOnly.FromDateTime(DateTime.Today).AddMonths(months);
        }

        // Метод начисления штрафа
        public void ApplyFine(decimal amount)
        {
            if (amount <= 0)
                throw new ArgumentOutOfRangeException(nameof(amount), "Сумма штрафа должна быть положительной.");
            FineAmount += amount;
        }

        // Метод погашения штрафа (полностью или частично)
        public void PayFine(decimal amount)
        {
            if (amount <= 0)
                throw new ArgumentOutOfRangeException(nameof(amount), "Сумма оплаты должна быть положительной.");
            if (amount > FineAmount)
                throw new ArgumentException("Сумма оплаты не может превышать задолженность.", nameof(amount));
            FineAmount -= amount;
        }

        // Переопределение ToString для подробного отображения информации о читателе
        public override string ToString()
        {
            string status = "";
            if (IsBlocked())
                status += $"\n[ЗАБЛОКИРОВАН до: {BanUntil.Value:dd.MM.yyyy}]";
            if (FineAmount > 0)
                status += $"\n[Задолженность: {FineAmount} руб.]";

            return $"[{CategoryName}]\nФИО: {FullName}\nБилет: {TicketNumber}\nРегистрация: {RegDay:dd.MM.yyyy}" +
                   (ReregDay is null ? "" : $"\nПеререгистрация: {ReregDay:dd.MM.yyyy}") + status;
        }
    }
}