using System;
using System.Collections.Generic;

namespace LibrarySystem.Models
{
    // Класс газеты
    public class Newspaper : Periodical
    {
        // Русское название вида произведения для отображения в таблицах
        public override string TypeName => "Газета";

        // Конструктор: передаёт все параметры в базовый класс Periodical
        public Newspaper(string title, List<string> authors, string cipher, int year,
                         string place, string publisher, string periodicalName,
                         int issueNumber, DateOnly issueDate)
            : base(title, authors, cipher, year, place, publisher, periodicalName, issueNumber, issueDate)
        {
        }
    }
}