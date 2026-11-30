using System;
using System.Linq;

namespace LibrarySystem.Models
{
    // Класс студента — наследник базового читателя
    // Покрывает и обычных студентов, и слушателей ПО/ФПК (различаются только категорией в enum)
    public class Student : Reader
    {
        // Поле для хранения названия факультета
        private string _faculty = "";

        // Поле для хранения номера учебной группы
        private string _groupId = "";

        // Свойство факультета с проверкой (обязательное поле, буквы, цифры и допустимые знаки)
        public string Faculty
        {
            get { return _faculty; }
            set { _faculty = Validator.ValidateRequiredText(value, "Факультет"); }
        }

        // Свойство номера группы с проверкой (допустимы буквы, цифры, дефис, пробел)
        public string GroupId
        {
            get { return _groupId; }
            set
            {
                if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException("Номер группы обязателен.");
                value = value.Trim();
                if (!value.All(c => char.IsLetterOrDigit(c) || c == '-' || c == ' '))
                    throw new ArgumentException("Номер группы содержит недопустимые символы.");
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
                throw new ArgumentException("Для класса Student допустимы только категории Student или PreparatoryStudent.");
            Faculty = faculty;
            GroupId = groupId;
        }

        // Метод смены категории при редактировании (студент <-> слушатель ПО/ФПК)
        public void ChangeCategory(ReaderCategory newCategory)
        {
            if (newCategory != ReaderCategory.Student && newCategory != ReaderCategory.PreparatoryStudent)
                throw new ArgumentException("Допустимы только категории Student или PreparatoryStudent.");
            Category = newCategory;
        }

        // Переопределение описания: добавляем факультет и группу к базовому выводу читателя
        public override string ToString()
        {
            return base.ToString() + $"\nФакультет: {Faculty}\nГруппа: {GroupId}";
        }
    }
}