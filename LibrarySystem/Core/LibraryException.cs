using System;

namespace LibrarySystem.Core
{
    // Собственный класс исключения 
    public class LibraryException : Exception
    {
        // Конструктор с сообщением об ошибке
        public LibraryException(string message) : base(message)  {}
    }
}