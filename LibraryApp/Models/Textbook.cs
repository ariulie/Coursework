using System;
using System.Collections.Generic;

namespace LibrarySystem.Models
{
    // Класс учебника
    public class Textbook : Work
    {
        // Поле для хранения предметной области
        private string _subject = "";

        // Поле для хранения курса обучения
        private int _course;

        // Поле для хранения типа издания 
        private string _editionType = "";

        // Свойство предметной области с валидацией (обязательное поле)
        public string Subject
        {
            get { return _subject; }
            set { _subject = Validator.ValidateRequiredText(value, "Предметная область"); }
        }

        // Свойство курса обучения с валидацией (от 1 до 6)
        public int Course
        {
            get { return _course; }
            set
            {
                if (value < 1 || value > 6)
                    throw new ArgumentException("Курс обучения должен быть от 1 до 6.");
                _course = value;
            }
        }

        // Свойство типа издания с валидацией (обязательное поле, пользователь может добавлять свои типы)
        public string EditionType
        {
            get { return _editionType; }
            set { _editionType = Validator.ValidateRequiredText(value, "Тип издания"); }
        }

        // Русское название вида произведения
        public override string TypeName => "Учебник";

        // Конструктор: принимает общие параметры произведения и специфичные для учебника атрибуты
        public Textbook(string title, List<string> authors, string cipher, int year,
                        string place, string publisher, string subject, int course, string editionType)
            : base(title, authors, cipher, year, place, publisher)
        {
            Subject = subject;
            Course = course;
            EditionType = editionType;
        }

        // Переопределение описания
        public override string ToString()
        {
            return base.ToString() + $"\nПредмет: {Subject}\nКурс: {Course}\nТип: {EditionType}";
        }
    }
}