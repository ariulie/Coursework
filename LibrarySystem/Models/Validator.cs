using System;
using System.Linq;

namespace LibrarySystem.Models
{
    // Статический класс с универсальными методами валидации
    public static class Validator
    {
        // Валидация ФИО: разрешает только буквы (любого алфавита) и дефис
        public static bool IsValidName(string value)
        {
            return value.All(c => char.IsLetter(c) || c == '-');
        }

        // Валидация для факультетов, кафедр, должностей, отделов, специальностей, названий произведений
        public static bool IsValidText(string value)
        {
            return value.All(c => char.IsLetterOrDigit(c) || c == ' ' || c == '-' ||
                                  c == '.' || c == ',' || c == '(' || c == ')' ||
                                  c == '"' || c == '«' || c == '»' || c == '\'' ||
                                  c == '/' || c == '№' || c == ':' || c == ';' ||
                                  c == '!' || c == '?' || c == '—' || c == '–' ||
                                  c == '+' || c == '#' || c == '&');
        }

        // Универсальный метод валидации обязательного текстового поля
        public static string ValidateRequiredText(string value, string fieldName)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException($"{fieldName} является обязательным полем.");
            value = value.Trim();
            if (value.Length < 2)
                throw new ArgumentException($"{fieldName} слишком короткое (минимум 2 символа).");
            if (!IsValidText(value))
                throw new ArgumentException($"{fieldName} содержит недопустимые символы.");
            return value;
        }

        // Валидация необязательного текстового поля
        public static string ValidateOptionalText(string? value, string fieldName)
        {
            if (string.IsNullOrWhiteSpace(value)) return "";
            value = value.Trim();
            if (!IsValidText(value))
                throw new ArgumentException($"{fieldName} содержит недопустимые символы.");
            return value;
        }
    }
}