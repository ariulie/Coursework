namespace LibrarySystem.Core
{
    // Интерфейс правила расчёта штрафа за просрочку возврата
    public interface IFinePolicy
    {
        // Метод расчёта суммы штрафа по числу дней просрочки
        decimal Calculate(int overdueDays);
    }
}
