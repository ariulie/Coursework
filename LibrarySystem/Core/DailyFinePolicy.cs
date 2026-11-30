using System;
namespace LibrarySystem.Core
{
    // Правило штрафа: фиксированная ставка за каждый день просрочки
    public class DailyFinePolicy : IFinePolicy
    {
        // Ставка по умолчанию за один день просрочки (условная величина, задаётся администрацией)
        public const decimal DefaultRate = 10m;

        // Ставка штрафа за один день
        private readonly decimal _ratePerDay;

        // Конструктор: принимает ставку штрафа
        public DailyFinePolicy(decimal ratePerDay = DefaultRate)
        {
            if (ratePerDay < 0)
                throw new ArgumentException("Ставка штрафа не может быть отрицательной.");
            _ratePerDay = ratePerDay;
        }

        // Метод расчёта штрафа: дни просрочки умножаются на ставку
        public decimal Calculate(int overdueDays)
        {
            return overdueDays > 0 ? overdueDays * _ratePerDay : 0m;
        }
    }
}
