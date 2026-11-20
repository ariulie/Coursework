using System;
using System.Linq;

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

        // Свойство названия кафедры с проверкой (обязательное поле, только буквы/пробелы)
        public string Department
        {
            get { return _department; }
            set
            {
                if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException("Название кафедры обязательно.", nameof(value));
                value = value.Trim();
                if (value.Length < 2) throw new ArgumentException("Название кафедры слишком короткое.", nameof(value));
                if (!IsValidTextWithSpaces(value)) throw new ArgumentException("Название кафедры содержит недопустимые символы.", nameof(value));
                _department = value;
            }
        }

        // Свойство должности с проверкой (обязательное поле)
        public string Position
        {
            get { return _position; }
            set
            {
                if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException("Должность обязательна.", nameof(value));
                value = value.Trim();
                if (value.Length < 2) throw new ArgumentException("Должность слишком короткая.", nameof(value));
                if (!IsValidTextWithSpaces(value)) throw new ArgumentException("Должность содержит недопустимые символы.", nameof(value));
                _position = value;
            }
        }

        // Свойство учёной степени (необязательное поле, но с валидацией, если указано)
        public string Degree
        {
            get { return _degree; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value) && !IsAlphaWithDots(value))
                    throw new ArgumentException("Степень содержит недопустимые символы.", nameof(value));
                _degree = value?.Trim() ?? "";
            }
        }

        // Свойство учёного звания (необязательное поле, но с валидацией, если указано)
        public string Title
        {
            get { return _title; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value) && !IsValidTextWithSpaces(value))
                    throw new ArgumentException("Звание содержит недопустимые символы.", nameof(value));
                _title = value?.Trim() ?? "";
            }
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

        // Приватный метод валидации для степени: буквы, пробелы и точки (например, "к.т.н.")
        private static bool IsAlphaWithDots(string value)
        {
            return value.All(c => char.IsLetter(c) || c == ' ' || c == '.');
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