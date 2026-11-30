using System;

namespace LibrarySystem.Models
{
    // Класс аспиранта — наследник базового читателя
    // Аспирант имеет право на выдачу на дом (в отличие от слушателей ПО/ФПК)
    public class Postgraduate : Reader
    {
        // Поле для хранения названия кафедры
        private string _department = "";

        // Поле для хранения специальности (например, "09.06.01 Информатика и вычислительная техника")
        private string _specialty = "";

        // Поле для хранения года обучения
        private int _yearOfStudy;

        // Поле для хранения ФИО научного руководителя (может быть пустым, если ещё не назначен)
        private string _supervisor = "";

        // Свойство названия кафедры с проверкой (обязательное поле)
        public string Department
        {
            get { return _department; }
            set { _department = Validator.ValidateRequiredText(value, "Кафедра"); }
        }

        // Свойство специальности с проверкой (обязательное поле)
        public string Specialty
        {
            get { return _specialty; }
            set { _specialty = Validator.ValidateRequiredText(value, "Специальность"); }
        }

        // Свойство года обучения с проверкой (от 1 до 4 — стандартный срок аспирантуры в РФ)
        public int YearOfStudy
        {
            get { return _yearOfStudy; }
            set
            {
                if (value < 1 || value > 4)
                    throw new ArgumentException("Год обучения должен быть от 1 до 4.");
                _yearOfStudy = value;
            }
        }

        // Свойство ФИО научного руководителя (необязательное поле)
        public string Supervisor
        {
            get { return _supervisor; }
            set { _supervisor = Validator.ValidateOptionalText(value, "Научный руководитель"); }
        }

        // Конструктор: принимает категорию Postgraduate и специфичные для аспиранта атрибуты
        public Postgraduate(string name, string surname, string patronymic,
                            string ticketNumber, DateOnly regDay, DateOnly? reregDay,
                            string department, string specialty, int yearOfStudy, string supervisor = "")
            : base(ReaderCategory.Postgraduate, name, surname, patronymic, ticketNumber, regDay, reregDay)
        {
            Department = department;
            Specialty = specialty;
            YearOfStudy = yearOfStudy;
            Supervisor = supervisor;
        }

        // Переопределение описания: добавляем кафедру, специальность, год обучения и научного руководителя
        public override string ToString()
        {
            string supervisorStr = string.IsNullOrEmpty(Supervisor) ? "" : $"\nНаучный руководитель: {Supervisor}";
            
            return base.ToString() + $"\nКафедра: {Department}\nСпециальность: {Specialty}\nГод обучения: {YearOfStudy}{supervisorStr}";
        }
    }
}