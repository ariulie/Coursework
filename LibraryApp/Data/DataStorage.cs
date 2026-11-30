using System;
using System.IO;
using System.Linq;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using LibrarySystem.Core;
using LibrarySystem.Models;

namespace LibrarySystem.Data
{
    // Статический класс сохранения и загрузки библиотеки в JSON-файл
    public static class DataStorage
    {
        // Настройки сериализации
        private static readonly JsonSerializerOptions Options = new()
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
            Converters = { new JsonStringEnumConverter() }
        };

        // Метод сохранения библиотеки в файл
        public static void Save(Library library, string path)
        {
            if (library is null)
                throw new ArgumentException("Библиотека не может быть пустой.");
            if (string.IsNullOrWhiteSpace(path))
                throw new ArgumentException("Путь к файлу не может быть пустым.");

            LibraryData data = new LibraryData
            {
                Halls = library.Halls.GetAll().Select(h => new HallDto
                {
                    Number = h.Number,
                    RacksCount = h.RacksCount,
                    ShelvesCount = h.ShelvesCount
                }).ToList(),
                ServicePoints = library.ServicePoints.GetAll().Select(p => new ServicePointDto
                {
                    Name = p.Name,
                    PointType = p.PointType,
                    FundType = p.FundType
                }).ToList(),
                Readers = library.Readers.GetAll().Select(ToDto).ToList(),
                Works = library.Catalog.GetAllWorks().Select(ToDto).ToList(),
                Copies = library.Catalog.GetAllCopies().Select(c => new CopyDto
                {
                    InventoryNumber = c.InventoryNumber,
                    Cipher = c.Work.Cipher,
                    Room = c.Location.Room,
                    Rack = c.Location.Rack,
                    Shelf = c.Location.Shelf,
                    OnlyReadingRoom = c.OnlyReadingRoom,
                    LoanPeriodDays = c.LoanPeriodDays
                }).ToList(),
                Loans = library.Loans.GetAll().Select(l => new LoanDto
                {
                    TicketNumber = l.Reader.TicketNumber,
                    InventoryNumber = l.Copy.InventoryNumber,
                    ServicePointName = l.ServicePoint.Name,
                    IssueDate = l.IssueDate,
                    DueDate = l.DueDate,
                    ReturnDate = l.ReturnDate
                }).ToList(),
                Orders = library.Orders.GetAll().Select(o => new OrderDto
                {
                    TicketNumber = o.Reader.TicketNumber,
                    Cipher = o.Work.Cipher,
                    OrderDate = o.OrderDate,
                    Status = o.Status
                }).ToList(),
                Dictionaries = library.Dictionaries.ToData()
            };

            string json = JsonSerializer.Serialize(data, Options);
            // Создаём каталог назначения, если его ещё нет
            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path))!);
            string tmp = path + ".tmp";
            File.WriteAllText(tmp, json);
            File.Move(tmp, path, overwrite: true);
        }

        // Метод загрузки библиотеки из файла
        public static Library Load(string path, out string? warning)
        {
            warning = null;
            if (string.IsNullOrWhiteSpace(path))
                throw new ArgumentException("Путь к файлу не может быть пустым.");

            if (!File.Exists(path))
            {
                Library fresh = new Library();
                fresh.Dictionaries.SeedDefaults();
                return fresh;
            }

            try
            {
                string json = File.ReadAllText(path);
                LibraryData data = JsonSerializer.Deserialize<LibraryData>(json, Options)
                    ?? throw new LibraryException("пустое содержимое файла.");
                return Restore(data);
            }
            catch (Exception ex) when (ex is JsonException or NotSupportedException or LibraryException
                                          or ArgumentException or InvalidOperationException)
            {
                // Перехватываем только повреждения данных
                string backupPath = $"{path}.{DateTime.Now:yyyyMMdd_HHmmss}.bak";
                try { File.Copy(path, backupPath, overwrite: true); }
                catch {}

                warning = $"Файл данных повреждён: {ex.Message}\nРезервная копия сохранена в {backupPath}. Создана пустая библиотека.";
                Library empty = new Library();
                empty.Dictionaries.SeedDefaults();
                return empty;
            }
        }

        // Метод восстановления библиотеки из DTO
        private static Library Restore(LibraryData data)
        {
            Library library = new Library();
            library.Dictionaries.LoadFrom(data.Dictionaries);

            foreach (HallDto h in data.Halls)
                library.Halls.Add(new StorageHall(h.Number, h.RacksCount, h.ShelvesCount));

            foreach (ServicePointDto p in data.ServicePoints)
                library.ServicePoints.Add(CreateServicePoint(p));

            foreach (ReaderDto r in data.Readers)
                library.AddReader(CreateReader(r));

            foreach (WorkDto w in data.Works)
                library.AddWork(CreateWork(w));

            foreach (CopyDto c in data.Copies)
            {
                Work work = library.Catalog.FindByCipher(c.Cipher)
                    ?? throw new LibraryException($"произведение с шифром \"{c.Cipher}\" не найдено.");
                Copy copy = new Copy(c.InventoryNumber, work,
                    new StorageLocation(c.Room, c.Rack, c.Shelf), c.OnlyReadingRoom, c.LoanPeriodDays);
                library.AddCopy(copy); // залы уже загружены, проверка места пройдёт
            }

            foreach (LoanDto l in data.Loans)
            {
                Reader reader = library.Readers.FindByTicket(l.TicketNumber)
                    ?? throw new LibraryException($"читатель с билетом \"{l.TicketNumber}\" не найден.");
                Copy copy = library.Catalog.FindByInventoryNumber(l.InventoryNumber)
                    ?? throw new LibraryException($"экземпляр \"{l.InventoryNumber}\" не найден.");
                ServicePoint point = library.ServicePoints.GetAll().FirstOrDefault(p =>
                        string.Equals(p.Name, l.ServicePointName, StringComparison.OrdinalIgnoreCase))
                    ?? throw new LibraryException($"пункт выдачи \"{l.ServicePointName}\" не найден.");

                // Restore сохраняет продлённый срок и дату возврата без пересчёта
                Loan loan = Loan.Restore(reader, copy, point, l.IssueDate, l.DueDate, l.ReturnDate);
                library.Loans.Add(loan);

                // Невозвращённая выдача делает экземпляр выданным
                if (!loan.IsReturned)
                    copy.MarkIssued();
            }

            foreach (OrderDto o in data.Orders)
            {
                Reader reader = library.Readers.FindByTicket(o.TicketNumber)
                    ?? throw new LibraryException($"читатель с билетом \"{o.TicketNumber}\" не найден.");
                Work work = library.Catalog.FindByCipher(o.Cipher)
                    ?? throw new LibraryException($"произведение с шифром \"{o.Cipher}\" не найдено.");
                library.Orders.AddRestored(Order.Restore(reader, work, o.OrderDate, o.Status));
            }

            return library;
        }

        // Метод создания пункта выдачи из DTO (тип определяет конструктор)
        private static ServicePoint CreateServicePoint(ServicePointDto dto)
        {
            if (dto.PointType == ServicePointType.Lending)
                return new ServicePoint(dto.Name, dto.FundType
                    ?? throw new LibraryException($"у абонемента \"{dto.Name}\" не указан вид фонда."));
            return new ServicePoint(dto.Name);
        }

        // Метод создания читателя из DTO
        private static Reader CreateReader(ReaderDto dto)
        {
            Reader reader = dto.Kind switch
            {
                nameof(Student) => new Student(dto.Category, dto.Name, dto.Surname, dto.Patronymic,
                    dto.TicketNumber, dto.RegDay, dto.ReregDay, dto.Faculty ?? "", dto.GroupId ?? ""),
                nameof(Teacher) => new Teacher(dto.Name, dto.Surname, dto.Patronymic,
                    dto.TicketNumber, dto.RegDay, dto.ReregDay,
                    dto.Department ?? "", dto.Position ?? "", dto.Degree ?? "", dto.Title ?? ""),
                nameof(Employee) => new Employee(dto.Name, dto.Surname, dto.Patronymic,
                    dto.TicketNumber, dto.RegDay, dto.ReregDay, dto.Department ?? "", dto.Position ?? ""),
                nameof(Postgraduate) => new Postgraduate(dto.Name, dto.Surname, dto.Patronymic,
                    dto.TicketNumber, dto.RegDay, dto.ReregDay,
                    dto.Department ?? "", dto.Specialty ?? "", dto.YearOfStudy ?? 0, dto.Supervisor ?? ""),
                _ => throw new LibraryException($"неизвестный тип читателя \"{dto.Kind}\".")
            };
            // Штраф и блокировка присваиваются после создания
            reader.BanUntil = dto.BanUntil;
            reader.FineAmount = dto.FineAmount;
            return reader;
        }

        // Метод создания произведения из DTO
        private static Work CreateWork(WorkDto dto)
        {
            return dto.Kind switch
            {
                nameof(Textbook) => new Textbook(dto.Title, dto.Authors, dto.Cipher, dto.Year, dto.Place, dto.Publisher,
                    dto.Subject ?? "", dto.Course ?? 0, dto.EditionType ?? ""),
                nameof(Novella) => new Novella(dto.Title, dto.Authors, dto.Cipher, dto.Year, dto.Place, dto.Publisher,
                    dto.Genre ?? "", dto.AgeRating ?? -1, dto.OriginalLanguage ?? "", dto.NovellaType ?? ""),
                nameof(Novel) => new Novel(dto.Title, dto.Authors, dto.Cipher, dto.Year, dto.Place, dto.Publisher,
                    dto.Genre ?? "", dto.AgeRating ?? -1, dto.OriginalLanguage ?? "", dto.Cycle ?? ""),
                nameof(Poem) => new Poem(dto.Title, dto.Authors, dto.Cipher, dto.Year, dto.Place, dto.Publisher,
                    dto.Genre ?? "", dto.AgeRating ?? -1, dto.OriginalLanguage ?? "", dto.PublicationForm ?? ""),
                nameof(Article) => new Article(dto.Title, dto.Authors, dto.Cipher, dto.Year, dto.Place, dto.Publisher,
                    dto.ArticleType ?? "", dto.JournalOrCollection ?? "", dto.Language ?? ""),
                nameof(Dissertation) => new Dissertation(dto.Title, dto.Authors, dto.Cipher, dto.Year, dto.Place, dto.Publisher,
                    dto.Degree ?? "", dto.Specialty ?? "", dto.Supervisor ?? ""),
                nameof(Referat) => new Referat(dto.Title, dto.Authors, dto.Cipher, dto.Year, dto.Place, dto.Publisher,
                    dto.ReferatType ?? "", dto.Discipline ?? "", dto.PageCount ?? 0),
                nameof(ConferenceTheses) => new ConferenceTheses(dto.Title, dto.Authors, dto.Cipher, dto.Year, dto.Place, dto.Publisher,
                    dto.ConferenceName ?? "", dto.ParticipationForm ?? "", dto.CollectionName ?? ""),
                nameof(Magazine) => new Magazine(dto.Title, dto.Authors, dto.Cipher, dto.Year, dto.Place, dto.Publisher,
                    dto.PeriodicalName ?? "", dto.IssueNumber ?? 0, dto.IssueDate ?? default),
                nameof(Newspaper) => new Newspaper(dto.Title, dto.Authors, dto.Cipher, dto.Year, dto.Place, dto.Publisher,
                    dto.PeriodicalName ?? "", dto.IssueNumber ?? 0, dto.IssueDate ?? default),
                _ => throw new LibraryException($"неизвестный вид произведения \"{dto.Kind}\".")
            };
        }

        // Метод сопоставления читателя с DTO
        private static ReaderDto ToDto(Reader reader)
        {
            ReaderDto dto = new ReaderDto
            {
                Category = reader.Category,
                Name = reader.Name,
                Surname = reader.Surname,
                Patronymic = reader.Patronymic,
                TicketNumber = reader.TicketNumber,
                RegDay = reader.RegDay,
                ReregDay = reader.ReregDay,
                BanUntil = reader.BanUntil,
                FineAmount = reader.FineAmount
            };
            switch (reader)
            {
                case Student s:
                    dto.Kind = nameof(Student);
                    dto.Faculty = s.Faculty;
                    dto.GroupId = s.GroupId;
                    break;
                case Teacher t:
                    dto.Kind = nameof(Teacher);
                    dto.Department = t.Department;
                    dto.Position = t.Position;
                    dto.Degree = t.Degree;
                    dto.Title = t.Title;
                    break;
                case Employee e:
                    dto.Kind = nameof(Employee);
                    dto.Department = e.Department;
                    dto.Position = e.Position;
                    break;
                case Postgraduate p:
                    dto.Kind = nameof(Postgraduate);
                    dto.Department = p.Department;
                    dto.Specialty = p.Specialty;
                    dto.YearOfStudy = p.YearOfStudy;
                    dto.Supervisor = p.Supervisor;
                    break;
                default:
                    throw new LibraryException($"Неизвестный тип читателя: {reader.GetType().Name}.");
            }
            return dto;
        }

        // Метод сопоставления произведения с DTO
        private static WorkDto ToDto(Work work)
        {
            WorkDto dto = new WorkDto
            {
                Title = work.Title,
                Authors = work.Authors.ToList(),
                Cipher = work.Cipher,
                Year = work.Year,
                Place = work.Place,
                Publisher = work.Publisher
            };
            switch (work)
            {
                case Textbook tb:
                    dto.Kind = nameof(Textbook);
                    dto.Subject = tb.Subject;
                    dto.Course = tb.Course;
                    dto.EditionType = tb.EditionType;
                    break;
                case Novella nv:
                    dto.Kind = nameof(Novella);
                    FillFiction(dto, nv);
                    dto.NovellaType = nv.NovellaType;
                    break;
                case Novel nl:
                    dto.Kind = nameof(Novel);
                    FillFiction(dto, nl);
                    dto.Cycle = nl.Cycle;
                    break;
                case Poem pm:
                    dto.Kind = nameof(Poem);
                    FillFiction(dto, pm);
                    dto.PublicationForm = pm.PublicationForm;
                    break;
                case Article ar:
                    dto.Kind = nameof(Article);
                    dto.ArticleType = ar.ArticleType;
                    dto.JournalOrCollection = ar.JournalOrCollection;
                    dto.Language = ar.Language;
                    break;
                case Dissertation ds:
                    dto.Kind = nameof(Dissertation);
                    dto.Degree = ds.Degree;
                    dto.Specialty = ds.Specialty;
                    dto.Supervisor = ds.Supervisor;
                    break;
                case Referat rf:
                    dto.Kind = nameof(Referat);
                    dto.ReferatType = rf.ReferatType;
                    dto.Discipline = rf.Discipline;
                    dto.PageCount = rf.PageCount;
                    break;
                case ConferenceTheses ct:
                    dto.Kind = nameof(ConferenceTheses);
                    dto.ConferenceName = ct.ConferenceName;
                    dto.ParticipationForm = ct.ParticipationForm;
                    dto.CollectionName = ct.CollectionName;
                    break;
                case Magazine mg:
                    dto.Kind = nameof(Magazine);
                    FillPeriodical(dto, mg);
                    break;
                case Newspaper np:
                    dto.Kind = nameof(Newspaper);
                    FillPeriodical(dto, np);
                    break;
                default:
                    throw new LibraryException($"Неизвестный вид произведения: {work.GetType().Name}.");
            }
            return dto;
        }

        // Заполнение общих художественных полей
        private static void FillFiction(WorkDto dto, FictionWork fiction)
        {
            dto.Genre = fiction.Genre;
            dto.AgeRating = fiction.AgeRating;
            dto.OriginalLanguage = fiction.OriginalLanguage;
        }

        // Заполнение общих полей периодики
        private static void FillPeriodical(WorkDto dto, Periodical periodical)
        {
            dto.PeriodicalName = periodical.PeriodicalName;
            dto.IssueNumber = periodical.IssueNumber;
            dto.IssueDate = periodical.IssueDate;
        }
    }
}