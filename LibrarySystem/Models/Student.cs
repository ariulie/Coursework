using System;
using System.Linq;

namespace LibrarySystem.Models
{
    // Класс студента — наследник базового читателя
    public class Student : Reader
    {
        // Поле для хранения названия факультета
        private string _faculty = "";

        // Поле для хранения номера учебной группы
        private string _groupId = "";

        // Свойство факультета с проверкой (не пустое, только буквы/пробелы/дефис)
        public string Faculty
        {
            get { return _faculty; }
            set
            {
                if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException("Название факультета обязательно.", nameof(value));
                value = value.Trim();
                if (value.Length < 2) throw new ArgumentException("Название факультета слишком короткое.", nameof(value));
                if (!IsAlphaWithSpaces(value)) throw new ArgumentException("Факультет содержит недопустимые символы.", nameof(value));
                _faculty = value;
            }
        }

        // Свойство номера группы с проверкой (допустимы буквы, цифры, дефис, пробел)
        public string GroupId
        {
            get { return _groupId; }
            set
            {
                if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException("Номер группы обязателен.", nameof(value));
                value = value.Trim();
                if (!value.All(c => char.IsLetterOrDigit(c) || c == '-' || c == ' '))
                    throw new ArgumentException("Номер группы содержит недопустимые символы.", nameof(value));
                _groupId = value;
            }
        }

        // Переопределение права выдачи на дом: слушатели ПО/ФПК читают только в залах
        public override bool TakeHomeAllowed
        {
            get { return Category != ReaderCategory.PreparatoryStudent; }
        }

        // Конструктор: принимает категорию (Student или PreparatoryStudent) и студенческие атрибуты
        public Student(ReaderCategory category, string name, string surname, string patronymic,
                       string ticketNumber, DateOnly regDay, DateOnly? reregDay,
                       string faculty, string groupId)
            : base(category, name, surname, patronymic, ticketNumber, regDay, reregDay)
        {
            // Защита от подмены категории: через Student можно создать только студента или слушателя ПО/ФПК
            if (category != ReaderCategory.Student && category != ReaderCategory.PreparatoryStudent)
                throw new ArgumentException("Для класса Student допустимы только категории Student или PreparatoryStudent.", nameof(category));
            Faculty = faculty;
            GroupId = groupId;
        }

        // Приватный метод валидации строки: буквы любого алфавита, пробелы и дефис
        private static bool IsAlphaWithSpaces(string value)
        {
            return value.All(c => char.IsLetter(c) || c == ' ' || c == '-');
        }

        // Переопределение описания: добавляем факультет и группу к базовому выводу читателя
        public override string ToString()
        {
            return base.ToString() + $"\nФакультет: {Faculty}\nГруппа: {GroupId}";
        }
    }
}