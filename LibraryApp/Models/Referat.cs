using System;
using System.Collections.Generic;

namespace LibrarySystem.Models
{
    // Класс реферата
    public class Referat : Work
    {
        // Поле для хранения типа реферата 
        private string _referatType = "";

        // Поле для хранения дисциплины
        private string _discipline = "";

        // Поле для хранения объёма в страницах
        private int _pageCount;

        // Свойство типа реферата с валидацией (обязательное поле, пользователь может добавлять свои типы)
        public string ReferatType
        {
            get { return _referatType; }
            set { _referatType = Validator.ValidateRequiredText(value, "Тип реферата"); }
        }

        // Свойство дисциплины с валидацией (обязательное поле)
        public string Discipline
        {
            get { return _discipline; }
            set { _discipline = Validator.ValidateRequiredText(value, "Дисциплина"); }
        }

        // Свойство объёма в страницах с проверкой (должно быть больше нуля)
        public int PageCount
        {
            get { return _pageCount; }
            set
            {
                if (value < 1 || value > 1000)
                    throw new ArgumentException("Объём реферата в страницах должен быть от 1 до 1000 страниц.");
                _pageCount = value;
            }
        }

        // Русское название вида произведения для отображения в таблицах
        public override string TypeName => "Реферат";

        // Конструктор: принимает общие параметры произведения и специфичные для реферата атрибуты
        public Referat(string title, List<string> authors, string cipher, int year,
                       string place, string publisher, string referatType, string discipline, int pageCount)
            : base(title, authors, cipher, year, place, publisher)
        {
            ReferatType = referatType;
            Discipline = discipline;
            PageCount = pageCount;
        }

        // Переопределение описания
        public override string ToString()
        {
            return base.ToString() + $"\nТип: {ReferatType}\nДисциплина: {Discipline}\nОбъём: {PageCount} стр.";
        }
    }
}