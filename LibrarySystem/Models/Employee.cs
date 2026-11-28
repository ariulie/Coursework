using System;
using System.Linq;

namespace LibrarySystem.Models
{
    // Класс сотрудника вуза — наследник базового читателя
    public class Employee : Reader
    {
        // Поле для хранения названия отдела
        private string _department = "";

        // Поле для хранения должности
        private string _position = "";

        // Свойство названия отдела с проверкой (обязательное поле, используем валидацию из базового класса)
        public string Department
        {
            get { return _department; }
            set { _department = ValidateRequiredText(value, "Отдел"); }
        }

        // Свойство должности с проверкой (обязательное поле, используем валидацию из базового класса)
        public string Position
        {
            get { return _position; }
            set { _position = ValidateRequiredText(value, "Должность"); }
        }

        // Конструктор: принимает категорию Employee и специфичные для сотрудника атрибуты
        public Employee(string name, string surname, string patronymic,
                        string ticketNumber, DateOnly regDay, DateOnly? reregDay,
                        string department, string position)
            : base(ReaderCategory.Employee, name, surname, patronymic, ticketNumber, regDay, reregDay)
        {
            Department = department;
            Position = position;
        }

        // Переопределение описания: добавляем отдел и должность к базовому выводу читателя
        public override string ToString()
        {
            return base.ToString() + $"\nОтдел: {Department}\nДолжность: {Position}";
        }
    }
}