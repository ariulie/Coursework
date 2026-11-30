using System.Collections.Generic;

namespace LibrarySystem.Models
{
    // Класс романа 
    public class Novel : FictionWork
    {
        // Поле для хранения названия цикла или серии (может быть пустым)
        private string _cycle = "";

        // Свойство названия цикла или серии (необязательное поле)
        public string Cycle
        {
            get { return _cycle; }
            set { _cycle = Validator.ValidateOptionalText(value, "Цикл/серия"); }
        }

        // Русское название вида произведения для отображения в таблицах
        public override string TypeName => "Роман";

        // Конструктор: принимает общие параметры произведения, художественные атрибуты и название цикла
        public Novel(string title, List<string> authors, string cipher, int year,
                     string place, string publisher, string genre, int ageRating,
                     string originalLanguage, string cycle = "")
            : base(title, authors, cipher, year, place, publisher, genre, ageRating, originalLanguage)
        {
            Cycle = cycle;
        }

        // Переопределение описания
        public override string ToString()
        {
            string cycleStr = string.IsNullOrEmpty(Cycle) ? "" : $"\nЦикл/серия: {Cycle}";
            return base.ToString() + cycleStr;
        }
    }
}