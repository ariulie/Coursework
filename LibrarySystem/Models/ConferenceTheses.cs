using System;
using System.Collections.Generic;

namespace LibrarySystem.Models
{
    // Класс тезисов докладов 
    public class ConferenceTheses : Work
    {
        // Поле для хранения названия конференции
        private string _conferenceName = "";

        // Поле для хранения формы участия 
        private string _participationForm = "";

        // Поле для хранения названия сборника, в котором опубликованы тезисы
        private string _collectionName = "";

        // Свойство названия конференции с валидацией (обязательное поле)
        public string ConferenceName
        {
            get { return _conferenceName; }
            set { _conferenceName = Validator.ValidateRequiredText(value, "Название конференции"); }
        }

        // Свойство формы участия с валидацией (обязательное поле, пользователь может добавлять свои формы)
        public string ParticipationForm
        {
            get { return _participationForm; }
            set { _participationForm = Validator.ValidateRequiredText(value, "Форма участия"); }
        }

        // Свойство названия сборника с валидацией (обязательное поле)
        public string CollectionName
        {
            get { return _collectionName; }
            set { _collectionName = Validator.ValidateRequiredText(value, "Название сборника"); }
        }

        // Русское название вида произведения для отображения в таблицах
        public override string TypeName => "Тезисы докладов";

        // Конструктор: принимает общие параметры произведения и специфичные для тезисов атрибуты
        public ConferenceTheses(string title, List<string> authors, string cipher, int year,
                                string place, string publisher, string conferenceName,
                                string participationForm, string collectionName)
            : base(title, authors, cipher, year, place, publisher)
        {
            ConferenceName = conferenceName;
            ParticipationForm = participationForm;
            CollectionName = collectionName;
        }

        // Переопределение описания
        public override string ToString()
        {
            return base.ToString() + $"\nКонференция: {ConferenceName}\nФорма участия: {ParticipationForm}\nСборник: {CollectionName}";
        }
    }
}