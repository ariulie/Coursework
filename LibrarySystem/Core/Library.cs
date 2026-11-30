using System;
using System.Collections.Generic;
using System.Linq;
using LibrarySystem.Models;
namespace LibrarySystem.Core
{
    // Главный класс библиотеки — координирует работу частей системы:
    // читателей, каталога, журнала выдач, залов, пунктов выдачи и заказов
    public class Library
    {
        // Правило расчёта штрафа (подставляется снаружи, по умолчанию — фиксированная ставка за день)
        private readonly IFinePolicy _finePolicy;

        // Правила выдачи экземпляра (подставляются снаружи, по умолчанию — три стандартных правила)
        private readonly IReadOnlyList<ILoanRule> _loanRules;

        // Регистрационный список читателей (только для чтения — замена объекта запрещена)
        public ReaderRegistry Readers { get; } = new();

        // Каталог произведений и экземпляров
        public Catalog Catalog { get; } = new();

        // Журнал выдач (записи не удаляются, история неизменяема)
        public LoanLog Loans { get; } = new();

        // Справочники значений для форм
        public Dictionaries Dictionaries { get; } = new();

        // Реестр залов-хранилищ
        public HallRegistry Halls { get; }

        // Реестр пунктов выдачи
        public ServicePointRegistry ServicePoints { get; }

        // Книга заказов
        public OrderBook Orders { get; }

        // Конструктор: правила штрафа и выдачи можно заменить без изменения класса
        public Library(IFinePolicy? finePolicy = null, IEnumerable<ILoanRule>? loanRules = null)
        {
            _finePolicy = finePolicy ?? new DailyFinePolicy();
            _loanRules = (loanRules ?? new ILoanRule[]
            {
                new ReaderStateRule(),
                new CopyAvailabilityRule(),
                new LendingRule()
            }).ToList();
            Halls = new HallRegistry(Catalog);
            ServicePoints = new ServicePointRegistry(Loans);
            Orders = new OrderBook(Readers, Catalog);
        }

        // Метод регистрации читателя
        public void AddReader(Reader reader)
        {
            Readers.Add(reader);
        }

        // Метод удаления читателя
        public void RemoveReader(Reader reader)
        {
            if (reader is null)
                throw new ArgumentException("Читатель не может быть пустым.");
            if (Loans.HasLoans(reader))
                throw new LibraryException("Нельзя удалить читателя: за ним числятся выдачи.");
            Readers.Remove(reader);
        }

        // Метод добавления произведения
        public void AddWork(Work work)
        {
            Catalog.AddWork(work);
        }

        // Метод удаления произведения
        public void RemoveWork(Work work)
        {
            if (work is null)
                throw new ArgumentException("Произведение не может быть пустым.");
            Catalog.RemoveWork(work);
        }

        // Метод добавления экземпляра с проверкой места хранения
        public void AddCopy(Copy copy)
        {
            if (copy is null)
                throw new ArgumentException("Экземпляр не может быть пустым.");
            StorageHall? hall = Halls.FindByNumber(copy.Location.Room);
            if (hall is null)
                throw new LibraryException($"Зал №{copy.Location.Room} не существует. Сначала добавьте зал.");
            if (!hall.Contains(copy.Location))
                throw new LibraryException($"Место хранения не входит в зал №{hall.Number}: доступно стеллажей — {hall.RacksCount}, полок — {hall.ShelvesCount}.");
            Catalog.AddCopy(copy);
        }

        // Метод удаления экземпляра
        public void RemoveCopy(Copy copy)
        {
            if (copy is null)
                throw new ArgumentException("Экземпляр не может быть пустым.");
            if (Loans.HasLoans(copy))
                throw new LibraryException("Нельзя удалить экземпляр: по нему есть записи в журнале выдач (история неизменяема).");
            Catalog.RemoveCopy(copy);
        }

        // Метод выдачи экземпляра читателю через пункт выдачи
        public Loan IssueBook(Reader reader, Copy copy, ServicePoint point, DateOnly date)
        {
            if (reader is null || copy is null || point is null)
                throw new ArgumentException("Читатель, экземпляр и пункт выдачи обязательны.");

            // Проверки существования объектов в системе
            if (!Readers.GetAll().Contains(reader))
                throw new LibraryException("Читатель не зарегистрирован в библиотеке.");
            if (!Catalog.GetAllCopies().Contains(copy))
                throw new LibraryException("Экземпляр отсутствует в каталоге.");
            if (!ServicePoints.GetAll().Contains(point))
                throw new LibraryException("Пункт выдачи не зарегистрирован в библиотеке.");
            if (date > DateOnly.FromDateTime(DateTime.Today))
                throw new LibraryException("Дата выдачи не может быть в будущем.");

            // Правила выдачи: новое правило добавляется новым классом, а не правкой этого метода
            foreach (ILoanRule rule in _loanRules)
                rule.Check(reader, copy, point);

            // Создаём запись
            Loan loan = new Loan(reader, copy, point, date);
            copy.MarkIssued();
            Loans.Add(loan);
            return loan;
        }

        // Метод возврата книги
        public decimal ReturnBook(Loan loan, DateOnly date)
        {
            if (loan is null)
                throw new ArgumentException("Запись о выдаче не может быть пустой.");
            if (!Loans.GetAll().Contains(loan))
                throw new LibraryException("Запись отсутствует в журнале выдач.");
            if (date > DateOnly.FromDateTime(DateTime.Today))
                throw new LibraryException("Дата возврата не может быть в будущем.");

            // Close бросит исключение при повторном возврате или раньше выдачи
            loan.Close(date);
            loan.Copy.MarkReturned();

            // Штраф за просрочку считает подставленное правило
            decimal fine = _finePolicy.Calculate(loan.OverdueDays(date));
            if (fine > 0)
                loan.Reader.ApplyFine(fine);
            return fine;
        }
    }
}