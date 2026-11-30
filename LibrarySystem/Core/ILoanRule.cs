using LibrarySystem.Models;
namespace LibrarySystem.Core
{
    // Интерфейс правила выдачи экземпляра читателю
    public interface ILoanRule
    {
        // Метод проверки правила: при нарушении бросает LibraryException
        void Check(Reader reader, Copy copy, ServicePoint point);
    }
}
