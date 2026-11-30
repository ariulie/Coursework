using System;
using System.Collections.Generic;
using System.Linq;

namespace LibrarySystem.Models
{
    // Абстрактный базовый класс для всех видов произведений в библиотечном фонде
    public abstract class Work
    {
        // Поле для хранения названия произведения
        private string _title = "";

        // Поле для хранения списка авторов
        private List<string> _authors = new();

        // Поле для хранения библиотечного шифра (уникальный идентификатор)
        private string _cipher = "";

        // Поле для хранения года издания
        private int _year;

        // Поле для хранения места издания (город)
        private string _place = "";

        // Поле для хранения названия издательства
        private string _publisher = "";

        // Свойство названия произведения с валидацией (обязательное поле)
        public string Title
        {
            get { return _title; }
            set { _title = Validator.ValidateRequiredText(value, "Название"); }
        }

        // Свойство списка авторов с валидацией (возвращает IReadOnlyList для защиты от внешних изменений)
        public IReadOnlyList<string> Authors
        {
            get { return _authors.AsReadOnly(); }
            set
            {
                if (value is null || value.Count == 0)
                    throw new ArgumentException("Список авторов не может быть пустым.");
                _authors = value.Select(a => Validator.ValidateRequiredText(a, "Имя автора")).ToList();
            }
        }

        // Свойство библиотечного шифра с валидацией (обязательное поле, уникальный идентификатор)
        public string Cipher
        {
            get { return _cipher; }
            set { _cipher = Validator.ValidateRequiredText(value, "Шифр"); }
        }

        // Свойство года издания с валидацией (от 1000 до текущего года)
        // virtual — наследник Periodical дополняет проверку согласованностью с датой выпуска
        public virtual int Year
        {
            get { return _year; }
            set
            {
                if (value < 1000 || value > DateTime.Now.Year)
                    throw new ArgumentException($"Год издания должен быть от 1000 до {DateTime.Now.Year}.");
                _year = value;
            }
        }

        // Свойство места издания (город) с валидацией (обязательное поле)
        public string Place
        {
            get { return _place; }
            set { _place = Validator.ValidateRequiredText(value, "Место издания"); }
        }

        // Свойство названия издательства с валидацией (обязательное поле)
        public string Publisher
        {
            get { return _publisher; }
            set { _publisher = Validator.ValidateRequiredText(value, "Издательство"); }
        }

        // Свойство авторов в виде строки через запятую (для отображения в таблицах)
        public string AuthorsText => string.Join(", ", _authors);

        // Виртуальное свойство русского названия вида произведения
        public virtual string TypeName => "Произведение";

        // Конструктор с параметрами 
        protected Work(string title, IReadOnlyList<string> authors, string cipher, int year, string place, string publisher)
        {
            Title = title;
            Authors = authors;
            Cipher = cipher;
            Year = year;
            Place = place;
            Publisher = publisher;
        }

        // Переопределение ToString для базового отображения информации о произведении
        public override string ToString()
        {
            return $"[{TypeName}]\n{Title}\nАвторы: {AuthorsText}\nШифр: {Cipher}\n{Year} г., {Place}: {Publisher}";
        }
    }
}
