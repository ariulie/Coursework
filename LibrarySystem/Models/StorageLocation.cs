using System;

namespace LibrarySystem.Models
{
    // Класс, представляющий физическое место хранения издания в библиотеке
    public class StorageLocation : IEquatable<StorageLocation>
    {
        // Поле для хранения номера зала
        private int _room;
        
        // Поле для хранения номера стеллажа
        private int _rack;
        
        // Поле для хранения номера полки
        private int _shelf;

        // Свойство номера зала с проверкой (номер должен быть положительным)
        public int Room
        {
            get { return _room; } 
            set 
            { 
                if (value <= 0) throw new ArgumentOutOfRangeException(nameof(value), "Номер зала должен быть больше нуля.");
                _room = value;
            }
        }

        // Свойство номера стеллажа с проверкой (номер должен быть положительным)
        public int Rack
        {
            get { return _rack; }
            set
            {
                if (value <= 0) throw new ArgumentOutOfRangeException(nameof(value), "Номер стеллажа должен быть больше нуля.");
                _rack = value;
            }
        }

        // Свойство номера полки с проверкой (номер должен быть положительным)
        public int Shelf
        {
            get { return _shelf; }
            set
            {
                if (value <= 0) throw new ArgumentOutOfRangeException(nameof(value), "Номер полки должен быть больше нуля.");
                _shelf = value;
            }
        }

        // Конструктор с параметрами (использует свойства для активации проверок валидации)
        public StorageLocation(int room, int rack, int shelf)
        {
            Room = room;
            Rack = rack;
            Shelf = shelf;
        }

        // Переопределение GetHashCode для корректной работы объекта в хэш-таблицах (например, в Dictionary или HashSet)
        public override int GetHashCode() => HashCode.Combine(Room, Rack, Shelf);

        // Реализация интерфейса IEquatable для эффективного сравнения объектов без боксинга
        public bool Equals(StorageLocation? other)
        {
            if (other is null) return false;
            if (ReferenceEquals(this, other)) return true;
            return Room == other._room && Rack == other._rack && Shelf == other._shelf;
        }

        // Переопределение базового метода Equals для совместимости с объектным типом
        public override bool Equals(object? obj)
        {
            return Equals(obj as StorageLocation);
        }

        // Перегрузка оператора == для удобства сравнения (требование для получения дополнительных баллов)
        public static bool operator ==(StorageLocation? sl1, StorageLocation? sl2)
        {
            if (ReferenceEquals(sl1, sl2)) return true;
            if (sl1 is null || sl2 is null) return false;
            return sl1.Equals(sl2);
        }

        // Перегрузка оператора != для полноты реализации парного оператора
        public static bool operator !=(StorageLocation? sl1, StorageLocation? sl2)
        {
            return !(sl1 == sl2);
        }

        // Переопределение ToString для удобного и читаемого вывода места хранения в интерфейсе пользователя
        public override string ToString()
        {
            return $"Зал {Room}, стеллаж {Rack}, полка {Shelf}";
        }
    }
}