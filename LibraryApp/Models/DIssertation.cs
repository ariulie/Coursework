using System;
using System.Collections.Generic;

namespace LibrarySystem.Models
{
    // Класс диссертации
    public class Dissertation : Work
    {
        // Поле для хранения учёной степени
        private string _degree = "";

        // Поле для хранения специальности 
        private string _specialty = "";

        // Поле для хранения ФИО научного руководителя (может быть пустым)
        private string _supervisor = "";

        // Свойство учёной степени с валидацией (обязательное поле)
        public string Degree
        {
            get { return _degree; }
            set { _degree = Validator.ValidateRequiredText(value, "Учёная степень"); }
        }

        // Свойство специальности с валидацией (обязательное поле)
        public string Specialty
        {
            get { return _specialty; }
            set { _specialty = Validator.ValidateRequiredText(value, "Специальность"); }
        }

        // Свойство ФИО научного руководителя с валидацией (необязательное поле)
        public string Supervisor
        {
            get { return _supervisor; }
            set { _supervisor = Validator.ValidateOptionalText(value, "Научный руководитель"); }
        }

        // Русское название вида произведения для отображения в таблицах
        public override string TypeName => "Диссертация";

        // Конструктор: принимает общие параметры произведения и специфичные для диссертации атрибуты
        public Dissertation(string title, List<string> authors, string cipher, int year,
                            string place, string publisher, string degree, string specialty, string supervisor = "")
            : base(title, authors, cipher, year, place, publisher)
        {
            Degree = degree;
            Specialty = specialty;
            Supervisor = supervisor;
        }

        // Переопределение описания
        public override string ToString()
        {
            string supervisorStr = string.IsNullOrEmpty(Supervisor) ? "" : $"\nНаучный руководитель: {Supervisor}";
            return base.ToString() + $"\nСтепень: {Degree}\nСпециальность: {Specialty}{supervisorStr}";
        }
    }
}