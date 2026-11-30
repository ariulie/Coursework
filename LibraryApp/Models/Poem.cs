using System.Collections.Generic;

namespace LibrarySystem.Models
{
    // Класс стиха
    public class Poem : FictionWork
    {
        // Поле для хранения формы публикации
        private string _publicationForm = "";

        // Свойство формы публикации с валидацией (обязательное поле, пользователь может добавлять свои формы)
        public string PublicationForm
        {
            get { return _publicationForm; }
            set { _publicationForm = Validator.ValidateRequiredText(value, "Форма публикации"); }
        }

        // Русское название вида произведения для отображения в таблицах
        public override string TypeName => "Стих";

        // Конструктор: принимает общие параметры произведения, художественные атрибуты и форму публикации
        public Poem(string title, List<string> authors, string cipher, int year,
                    string place, string publisher, string genre, int ageRating,
                    string originalLanguage, string publicationForm)
            : base(title, authors, cipher, year, place, publisher, genre, ageRating, originalLanguage)
        {
            PublicationForm = publicationForm;
        }

        // Переопределение описания
        public override string ToString()
        {
            return base.ToString() + $"\nФорма публикации: {PublicationForm}";
        }
    }
}