using LibrarySystem.Models;
namespace LibrarySystem.Core
{
    // Правило: читатель не заблокирован и не имеет непогашенных штрафов
    public class ReaderStateRule : ILoanRule
    {
        public void Check(Reader reader, Copy copy, ServicePoint point)
        {
            if (reader.IsBlocked())
                throw new LibraryException($"Читатель заблокирован до {reader.BanUntil:dd.MM.yyyy}.");
            if (reader.FineAmount > 0)
                throw new LibraryException($"У читателя непогашенный штраф: {reader.FineAmount} руб. Выдача невозможна до оплаты.");
        }
    }

    // Правило: экземпляр доступен для выдачи
    public class CopyAvailabilityRule : ILoanRule
    {
        public void Check(Reader reader, Copy copy, ServicePoint point)
        {
            if (!copy.IsAvailable)
                throw new LibraryException("Экземпляр уже выдан другому читателю.");
        }
    }

    // Правило абонемента: для читального зала ограничений на дом нет
    public class LendingRule : ILoanRule
    {
        public void Check(Reader reader, Copy copy, ServicePoint point)
        {
            if (point.PointType != ServicePointType.Lending)
                return;
            if (copy.OnlyReadingRoom)
                throw new LibraryException("Этот экземпляр выдаётся только в читальном зале.");
            if (!reader.TakeHomeAllowed)
                throw new LibraryException("Данной категории читателей выдача на дом запрещена (только читальный зал).");
        }
    }
}
