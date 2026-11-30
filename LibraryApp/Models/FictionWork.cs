using System;
using System.Collections.Generic;

namespace LibrarySystem.Models
{
    // Абстрактный класс художественного произведения
    public abstract class FictionWork : Work
    {
        // Поле для хранения жанра
        private string _genre = "";

        // Поле для хранения возрастной маркировки (0, 6, 12, 16, 18)
        private int _ageRating;

        // Поле для хранения языка оригинала 
        private string _originalLanguage = "";

        // Свойство жанра с валидацией (обязательное поле)
        public string Genre
        {
            get { return _genre; }
            set { _genre = Validator.ValidateRequiredText(value, "Жанр"); }
        }

        // Свойство возрастной маркировки с валидацией (допустимые значения: 0, 6, 12, 16, 18)
        public int AgeRating
        {
            get { return _ageRating; }
            set
            {
                if (value != 0 && value != 6 && value != 12 && value != 16 && value != 18)
                    throw new ArgumentException("Возрастная маркировка должна быть 0, 6, 12, 16 или 18.");
                _ageRating = value;
            }
        }

        // Свойство языка оригинала с валидацией (обязательное поле)
        public string OriginalLanguage
        {
            get { return _originalLanguage; }
            set { _originalLanguage = Validator.ValidateRequiredText(value, "Язык оригинала"); }
        }

        // Свойство возрастной маркировки в текстовом виде для отображения в таблицах (например, "12+")
        public string AgeRatingText => $"{AgeRating}+";

        // Абстрактное свойство русского названия вида произведения
        public abstract override string TypeName { get; }

        // Защищённый конструктор: класс абстрактный, используется только наследниками
        // Принимает общие параметры произведения и специфичные для художественного атрибуты
        protected FictionWork(string title, List<string> authors, string cipher, int year,
                              string place, string publisher, string genre, int ageRating, string originalLanguage)
            : base(title, authors, cipher, year, place, publisher)
        {
            Genre = genre;
            AgeRating = ageRating;
            OriginalLanguage = originalLanguage;
        }

        // Переопределение описания
        public override string ToString()
        {
            return base.ToString() + $"\nЖанр: {Genre}\nВозрастное ограничение: {AgeRatingText}\nЯзык оригинала: {OriginalLanguage}";
        }
    }
}