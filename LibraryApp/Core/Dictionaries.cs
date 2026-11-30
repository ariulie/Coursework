using System;
using System.Collections.Generic;
using System.Linq;
using LibrarySystem.Models;

namespace LibrarySystem.Core
{
    // Класс справочников для хранения списков значений
    public class Dictionaries
    {
        // Внутренний словарь: ключ — название справочника, значение — список строк
        private readonly Dictionary<string, List<string>> _data = new();

        // Метод получения всех значений справочника по ключу
        public List<string> GetValues(string key)
        {
            if (string.IsNullOrWhiteSpace(key))
                throw new ArgumentException("Ключ справочника не может быть пустым.");
            return _data.TryGetValue(key, out var values)
                ? values.OrderBy(v => v).ToList()
                : new List<string>();
        }

        // Метод добавления значения в справочник
        public void AddValue(string key, string value)
        {
            if (string.IsNullOrWhiteSpace(key))
                throw new ArgumentException("Ключ справочника не может быть пустым.");

            // Валидация через Validator
            value = Validator.ValidateRequiredText(value, "Значение справочника");

            if (!_data.ContainsKey(key))
                _data[key] = new List<string>();

            // Проверка на дубликат без учёта регистра
            if (_data[key].Any(v => string.Equals(v, value, StringComparison.OrdinalIgnoreCase)))
                throw new LibraryException($"Значение \"{value}\" уже существует в справочнике.");

            _data[key].Add(value);
        }

        // Метод удаления значения из справочника
        public void RemoveValue(string key, string value)
        {
            if (string.IsNullOrWhiteSpace(key))
                throw new ArgumentException("Ключ справочника не может быть пустым.");
            if (!_data.TryGetValue(key, out var list) || !list.Remove(value))
                throw new LibraryException("Такого значения нет в справочнике.");
        }

        // Метод переименования значения в справочнике
        public void RenameValue(string key, string oldValue, string newValue)
        {
            if (string.IsNullOrWhiteSpace(key))
                throw new ArgumentException("Ключ справочника не может быть пустым.");
            if (!_data.TryGetValue(key, out var list))
                throw new LibraryException("Справочник не найден.");

            int index = list.IndexOf(oldValue);
            if (index < 0)
                throw new LibraryException("Такого значения нет в справочнике.");

            // Валидация нового значения
            newValue = Validator.ValidateRequiredText(newValue, "Значение справочника");

            // Проверка на дубликат без учёта регистра
            if (list.Any(v => string.Equals(v, newValue, StringComparison.OrdinalIgnoreCase)))
                throw new LibraryException($"Значение \"{newValue}\" уже существует.");

            list[index] = newValue;
        }

        // Метод получения списка всех ключей справочников
        public List<string> GetKeys()
        {
            return new List<string>(_data.Keys);
        }

        // Метод проверки существования справочника
        public bool ContainsKey(string key)
        {
            if (string.IsNullOrWhiteSpace(key))
                throw new ArgumentException("Ключ справочника не может быть пустым.");
            return _data.ContainsKey(key);
        }

        // Метод удаления справочника целиком
        public bool Remove(string key)
        {
            if (string.IsNullOrWhiteSpace(key))
                throw new ArgumentException("Ключ справочника не может быть пустым.");
            return _data.Remove(key);
        }

        // Метод получения копии внутреннего словаря для сохранения в файл
        public Dictionary<string, List<string>> ToData()
        {
            var copy = new Dictionary<string, List<string>>();
            foreach (var pair in _data)
                copy[pair.Key] = new List<string>(pair.Value);
            return copy;
        }

        // Метод загрузки справочников из файла: очищает текущие и заполняет загруженными
        public void LoadFrom(Dictionary<string, List<string>> data)
        {
            if (data is null)
                throw new ArgumentException("Данные справочников не могут быть пустыми.");
            _data.Clear();
            foreach (var pair in data)
                _data[pair.Key] = new List<string>(pair.Value);
        }

        // Метод заполнения справочников стартовыми значениями
        public void SeedDefaults()
        {
            if (_data.Count > 0) return;

            // Факультеты
            AddValue(DictionaryKeys.Faculty, "АВТФ");
            AddValue(DictionaryKeys.Faculty, "МТФ");
            AddValue(DictionaryKeys.Faculty, "ФПМИ");
            AddValue(DictionaryKeys.Faculty, "ФГО");
            AddValue(DictionaryKeys.Faculty, "РЭФ");

            // Кафедры
            AddValue(DictionaryKeys.Department, "Кафедра АСУ");
            AddValue(DictionaryKeys.Department, "Кафедра ИМ");
            AddValue(DictionaryKeys.Department, "Кафедра ВТ");

            // Отделы
            AddValue(DictionaryKeys.EmployeeDepartment, "Отдел кадров");
            AddValue(DictionaryKeys.EmployeeDepartment, "Бухгалтерия");
            AddValue(DictionaryKeys.EmployeeDepartment, "IT-отдел");

            // Должности ППС
            AddValue(DictionaryKeys.TeacherPosition, "Доцент");
            AddValue(DictionaryKeys.TeacherPosition, "Профессор");
            AddValue(DictionaryKeys.TeacherPosition, "Ст. преподаватель");

            // Должности сотрудников
            AddValue(DictionaryKeys.EmployeePosition, "Инженер");
            AddValue(DictionaryKeys.EmployeePosition, "Методист");
            AddValue(DictionaryKeys.EmployeePosition, "Лаборант");

            // Учёные степени
            AddValue(DictionaryKeys.Degree, "к.т.н.");
            AddValue(DictionaryKeys.Degree, "д.т.н.");
            AddValue(DictionaryKeys.Degree, "к.ф.-м.н.");

            // Учёные звания
            AddValue(DictionaryKeys.Title, "Доцент");
            AddValue(DictionaryKeys.Title, "Профессор");
            AddValue(DictionaryKeys.Title, "Ст. научный сотрудник");

            // Жанры
            AddValue(DictionaryKeys.Genre, "Фантастика");
            AddValue(DictionaryKeys.Genre, "Детектив");
            AddValue(DictionaryKeys.Genre, "Роман");
            AddValue(DictionaryKeys.Genre, "Классика");

            // Языки
            AddValue(DictionaryKeys.Language, "Русский");
            AddValue(DictionaryKeys.Language, "Английский");
            AddValue(DictionaryKeys.Language, "Немецкий");

            // Типы изданий
            AddValue(DictionaryKeys.EditionType, "Теория");
            AddValue(DictionaryKeys.EditionType, "Задачник");
            AddValue(DictionaryKeys.EditionType, "Практикум");
        }
    }
}