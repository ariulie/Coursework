using System;

namespace LibrarySystem.Models
{
    // Класс профессорско-преподавательского состава (ППС) — наследник базового читателя
    public class Teacher : Reader
    {
        // Поле для хранения названия кафедры
        private string _department = "";

        // Поле для хранения должности
        private string _position = "";

        // Поле для хранения учёной степени (может быть пустым, если нет степени)
        private string _degree = "";

        // Поле для хранения учёного звания (может быть пустым, если нет звания)
        private string _title = "";

        // Свойство названия кафедры с проверкой (обязательное поле, буквы, цифры и допустимые знаки)
        public string Department
        {
            get { return _department; }
            set { _department = Validator.ValidateRequiredText(value, "Кафедра"); }
        }

        // Свойство должности с проверкой (обязательное поле, буквы, цифры и допустимые знаки)
        public string Position
        {
            get { return _position; }
            set { _position = Validator.ValidateRequiredText(value, "Должность"); }
        }

        // Свойство учёной степени (необязательное поле, но с валидацией, если указано)
        public string Degree
        {
            get { return _degree; }
            set { _degree = Validator.ValidateOptionalText(value, "Степень"); }
        }

        // Свойство учёного звания (необязательное поле, но с валидацией, если указано)
        public string Title
        {
            get { return _title; }
            set { _title = Validator.ValidateOptionalText(value, "Звание"); }
        }

        // Конструктор: принимает категорию AcademicStaff и специфичные для ППС атрибуты
        public Teacher(string name, string surname, string patronymic,
                       string ticketNumber, DateOnly regDay, DateOnly? reregDay,
                       string department, string position, string degree = "", string title = "")
            : base(ReaderCategory.AcademicStaff, name, surname, patronymic, ticketNumber, regDay, reregDay)
        {
            Department = department;
            Position = position;
            Degree = degree;
            Title = title;
        }

        // Переопределение описания: добавляем кафедру, должность, степень и звание
        public override string ToString()
        {
            string degreeStr = string.IsNullOrEmpty(Degree) ? "" : $"\nСтепень: {Degree}";
            string titleStr = string.IsNullOrEmpty(Title) ? "" : $"\nЗвание: {Title}";
            
            return base.ToString() + $"\nКафедра: {Department}\nДолжность: {Position}{degreeStr}{titleStr}";
        }
    }
}