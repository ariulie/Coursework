using System;
using System.Collections.Generic;

namespace LibrarySystem.Models
{
    // Класс журнала
    public class Magazine : Periodical
    {
        // Русское название вида произведения для отображения в таблицах
        public override string TypeName => "Журнал";

        // Конструктор: передаёт все параметры в базовый класс Periodical
        public Magazine(string title, List<string> authors, string cipher, int year,
                        string place, string publisher, string periodicalName,
                        int issueNumber, DateOnly issueDate)
            : base(title, authors, cipher, year, place, publisher, periodicalName, issueNumber, issueDate)
        {
        }
    }
}