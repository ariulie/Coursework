using System.Collections.Generic;

namespace LibrarySystem.Models
{
    // Класс статьи 
    public class Article : Work
    {
        // Поле для хранения типа статьи 
        private string _articleType = "";

        // Поле для хранения названия журнала или сборника, в котором опубликована статья
        private string _journalOrCollection = "";

        // Поле для хранения языка публикации 
        private string _language = "";

        // Свойство типа статьи с валидацией (обязательное поле, пользователь может добавлять свои типы)
        public string ArticleType
        {
            get { return _articleType; }
            set { _articleType = Validator.ValidateRequiredText(value, "Тип статьи"); }
        }

        // Свойство названия журнала или сборника с валидацией (обязательное поле)
        public string JournalOrCollection
        {
            get { return _journalOrCollection; }
            set { _journalOrCollection = Validator.ValidateRequiredText(value, "Журнал/сборник"); }
        }

        // Свойство языка публикации с валидацией (обязательное поле)
        public string Language
        {
            get { return _language; }
            set { _language = Validator.ValidateRequiredText(value, "Язык публикации"); }
        }

        // Русское название вида произведения для отображения в таблицах
        public override string TypeName => "Статья";

        // Конструктор: принимает общие параметры произведения и специфичные для статьи атрибуты
        public Article(string title, List<string> authors, string cipher, int year,
                       string place, string publisher, string articleType,
                       string journalOrCollection, string language)
            : base(title, authors, cipher, year, place, publisher)
        {
            ArticleType = articleType;
            JournalOrCollection = journalOrCollection;
            Language = language;
        }

        // Переопределение описания
        public override string ToString()
        {
            return base.ToString() + $"\nТип статьи: {ArticleType}\nЖурнал/сборник: {JournalOrCollection}\nЯзык: {Language}";
        }
    }
}