using System;

namespace LibrarySystem.Models
{
    // Класс экземпляра произведения 
    public class Copy
    {
        // Поле для хранения инвентарного номера (уникальный идентификатор экземпляра)
        private string _inventoryNumber = "";

        // Поле для хранения ссылки на произведение
        private Work _work = null!;

        // Поле для хранения места хранения (зал, стеллаж, полка)
        private StorageLocation _location = null!;

        // Поле флага "только читальный зал" (true — нельзя выдавать на дом)
        private bool _onlyReadingRoom;

        // Поле срока выдачи в днях (от 1 до 365)
        private int _loanPeriodDays;

        // Поле статуса наличия (true — доступен для выдачи)
        private bool _isAvailable;

        // Свойство инвентарного номера с валидацией (обязательное поле)
        public string InventoryNumber
        {
            get { return _inventoryNumber; }
            set { _inventoryNumber = Validator.ValidateRequiredText(value, "Инвентарный номер"); }
        }

        // Свойство произведения 
        public Work Work
        {
            get { return _work; }
            set
            {
                if (value is null) throw new ArgumentException("Произведение не может быть пустым.");
                _work = value;
            }
        }

        // Свойство места хранения 
        public StorageLocation Location
        {
            get { return _location; }
            set
            {
                if (value is null) throw new ArgumentException("Место хранения не может быть пустым.");
                _location = value;
            }
        }

        // Свойство флага "только читальный зал"
        public bool OnlyReadingRoom
        {
            get { return _onlyReadingRoom; }
            set { _onlyReadingRoom = value; }
        }

        // Свойство срока выдачи в днях с проверкой (от 1 до 365)
        public int LoanPeriodDays
        {
            get { return _loanPeriodDays; }
            set
            {
                if (value < 1 || value > 365)
                    throw new ArgumentException("Срок выдачи должен быть от 1 до 365 дней.");
                _loanPeriodDays = value;
            }
        }

        // Свойство статуса наличия (true — доступен для выдачи)
        public bool IsAvailable
        {
            get { return _isAvailable; }
            private set { _isAvailable = value; }
        }

        // Конструктор: принимает все параметры экземпляра и устанавливает статус "в наличии"
        public Copy(string inventoryNumber, Work work, StorageLocation location,
                    bool onlyReadingRoom, int loanPeriodDays)
        {
            InventoryNumber = inventoryNumber;
            Work = work;
            Location = location;
            OnlyReadingRoom = onlyReadingRoom;
            LoanPeriodDays = loanPeriodDays;
            IsAvailable = true; // Новый экземпляр всегда доступен
        }

        // Метод пометки экземпляра как выданного (меняет статус наличия)
        public void MarkIssued()
        {
            if (!_isAvailable)
                throw new InvalidOperationException("Экземпляр уже выдан и не может быть выдан повторно.");
            _isAvailable = false;
        }

        // Метод пометки экземпляра как возвращённого (меняет статус наличия)
        public void MarkReturned()
        {
            if (_isAvailable)
                throw new InvalidOperationException("Экземпляр уже находится в библиотеке и не может быть возвращён.");
            _isAvailable = true;
        }

        // Переопределение ToString для отображения информации об экземпляре
        public override string ToString()
        {
            string status = _isAvailable ? "В наличии" : "Выдан";
            string restriction = _onlyReadingRoom ? " [Только читальный зал]" : "";
            return $"Инв. №: {InventoryNumber}{restriction}\n{Work}\nМесто: {Location}\nСтатус: {status}\nСрок выдачи: {LoanPeriodDays} дн.";
        }
    }
}