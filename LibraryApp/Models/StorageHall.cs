using System;

namespace LibrarySystem.Models
{
    // Класс зала-хранилища — физическое помещение для хранения изданий
    public class StorageHall
    {
        // Поле для хранения номера зала
        private int _number;

        // Поле для хранения количества стеллажей
        private int _racksCount;

        // Поле для хранения количества полок на стеллаже
        private int _shelvesCount;

        // Свойство номера зала с проверкой неизменяемое
        public int Number
        {
            get { return _number; }
            private set
            {
                if (value <= 0) throw new ArgumentException("Номер зала должен быть больше нуля.");
                _number = value;
            }
        }

        // Свойство количества стеллажей с проверкой 
        public int RacksCount
        {
            get { return _racksCount; }
            set
            {
                if (value <= 0) throw new ArgumentException("Количество стеллажей должно быть больше нуля.");
                _racksCount = value;
            }
        }

        // Свойство количества полок с проверкой 
        public int ShelvesCount
        {
            get { return _shelvesCount; }
            set
            {
                if (value <= 0) throw new ArgumentException("Количество полок должно быть больше нуля.");
                _shelvesCount = value;
            }
        }

        // Конструктор: принимает номер зала, количество стеллажей и полок
        public StorageHall(int number, int racksCount, int shelvesCount)
        {
            Number = number;
            RacksCount = racksCount;
            ShelvesCount = shelvesCount;
        }
        
        // Метод проверки, что место хранения находится внутри этого зала
        public bool Contains(StorageLocation location)
        {
            return location.Room == Number && location.Rack <= RacksCount && location.Shelf <= ShelvesCount;
        }

        // Переопределение ToString для отображения информации о зале-хранилище
        public override string ToString()
        {
            return $"Зал №{Number}: {RacksCount} стеллажей, {ShelvesCount} полок на стеллаже";
        }
    }
}