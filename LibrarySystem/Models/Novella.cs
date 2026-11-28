using System;
using System.Collections.Generic;

namespace LibrarySystem.Models
{
    // Класс повести — наследник художественного произведения
    public class Novella : FictionWork
    {
        // Поле для хранения типа повести
        private string _novellaType = "";

        // Свойство типа повести с валидацией (обязательное поле, пользователь может добавлять свои типы)
        public string NovellaType
        {
            get { return _novellaType; }
            set { _novellaType = Validator.ValidateRequiredText(value, "Тип повести"); }
        }

        // Русское название вида произведения для отображения в таблицах
        public override string TypeName => "Повесть";

        // Конструктор: принимает общие параметры произведения, художественные атрибуты и тип повести
        public Novella(string title, List<string> authors, string cipher, int year,
                       string place, string publisher, string genre, int ageRating,
                       string originalLanguage, string novellaType)
            : base(title, authors, cipher, year, place, publisher, genre, ageRating, originalLanguage)
        {
            NovellaType = novellaType;
        }

        // Переопределение описания
        public override string ToString()
        {
            return base.ToString() + $"\nТип повести: {NovellaType}";
        }
    }
}