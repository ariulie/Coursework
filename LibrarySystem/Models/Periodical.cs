using System;
using System.Collections.Generic;

namespace LibrarySystem.Models
{
    // Абстрактный класс периодического издания
    public abstract class Periodical : Work
    {
        // Поле для хранения названия периодического издания 
        private string _periodicalName = "";

        // Поле для хранения номера выпуска
        private int _issueNumber;

        // Поле для хранения даты выпуска
        private DateOnly _issueDate;

        // Свойство названия периодического издания с валидацией (обязательное поле)
        public string PeriodicalName
        {
            get { return _periodicalName; }
            set { _periodicalName = Validator.ValidateRequiredText(value, "Название периодики"); }
        }

        // Свойство номера выпуска с проверкой 
        public int IssueNumber
        {
            get { return _issueNumber; }
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Номер выпуска должен быть больше нуля.");
                _issueNumber = value;
            }
        }

        // Свойство даты выпуска с проверкой (не может быть в будущем и должен совпадать с годом издания)
        public DateOnly IssueDate
        {
            get { return _issueDate; }
            set
            {
                if (value > DateOnly.FromDateTime(DateTime.Today))
                    throw new ArgumentException("Дата выпуска не может быть в будущем.");
                if (value.Year != Year)
                    throw new ArgumentException($"Год выпуска ({value.Year}) должен совпадать с годом издания ({Year}).");
                _issueDate = value;
            }
        }
        // Одновременное изменение года и даты выпуска (чтобы они не расходились)
        public void SetPublicationDate(int year, DateOnly issueDate)
        {
            if (issueDate.Year != year)
                throw new ArgumentException("Год выпуска должен совпадать с годом издания.");
            Year = year;
            IssueDate = issueDate;
        }

        // Защищённый конструктор: класс абстрактный, используется только наследниками
        protected Periodical(string title, List<string> authors, string cipher, int year,
                             string place, string publisher, string periodicalName,
                             int issueNumber, DateOnly issueDate)
            : base(title, authors, cipher, year, place, publisher)
        {
            PeriodicalName = periodicalName;
            IssueNumber = issueNumber;
            IssueDate = issueDate;
        }

        // Переопределение описания
        public override string ToString()
        {
            return base.ToString() + $"\nПериодика: {PeriodicalName}\nВыпуск №{IssueNumber} от {IssueDate:dd.MM.yyyy}";
        }
    }
}