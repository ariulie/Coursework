using System;
using System.Collections.Generic;
using LibrarySystem.Models;

namespace LibrarySystem.Data
{
    // DTO читателя: плоское представление для сохранения в JSON
    // Kind — имя конкретного класса; специфичные поля чужих типов остаются null
    public class ReaderDto
    {
        public string Kind { get; set; } = "";
        public ReaderCategory Category { get; set; }
        public string Name { get; set; } = "";
        public string Surname { get; set; } = "";
        public string Patronymic { get; set; } = "";
        public string TicketNumber { get; set; } = "";
        public DateOnly RegDay { get; set; }
        public DateOnly? ReregDay { get; set; }
        public DateOnly? BanUntil { get; set; }
        public decimal FineAmount { get; set; }

        // Поля Student
        public string? Faculty { get; set; }
        public string? GroupId { get; set; }

        // Общее поле Teacher / Employee / Postgraduate
        public string? Department { get; set; }

        // Поля Teacher / Employee
        public string? Position { get; set; }

        // Поля Teacher
        public string? Degree { get; set; }
        public string? Title { get; set; }

        // Поля Postgraduate
        public string? Specialty { get; set; }
        public int? YearOfStudy { get; set; }
        public string? Supervisor { get; set; }
    }

    // DTO произведения: общие поля плюс специфичные поля всех 10 конкретных видов
    public class WorkDto
    {
        public string Kind { get; set; } = "";
        public string Title { get; set; } = "";
        public List<string> Authors { get; set; } = new();
        public string Cipher { get; set; } = "";
        public int Year { get; set; }
        public string Place { get; set; } = "";
        public string Publisher { get; set; } = "";

        // Поля Textbook
        public string? Subject { get; set; }
        public int? Course { get; set; }
        public string? EditionType { get; set; }

        // Общие поля художественных (Novella / Novel / Poem)
        public string? Genre { get; set; }
        public int? AgeRating { get; set; }
        public string? OriginalLanguage { get; set; }

        // Поле Novella
        public string? NovellaType { get; set; }

        // Поле Novel
        public string? Cycle { get; set; }

        // Поле Poem
        public string? PublicationForm { get; set; }

        // Поля Article
        public string? ArticleType { get; set; }
        public string? JournalOrCollection { get; set; }
        public string? Language { get; set; }

        // Поля Dissertation
        public string? Degree { get; set; }
        public string? Specialty { get; set; }
        public string? Supervisor { get; set; }

        // Поля Referat
        public string? ReferatType { get; set; }
        public string? Discipline { get; set; }
        public int? PageCount { get; set; }

        // Поля ConferenceTheses
        public string? ConferenceName { get; set; }
        public string? ParticipationForm { get; set; }
        public string? CollectionName { get; set; }

        // Общие поля периодики (Magazine / Newspaper)
        public string? PeriodicalName { get; set; }
        public int? IssueNumber { get; set; }
        public DateOnly? IssueDate { get; set; }
    }

    // DTO зала-хранилища
    public class HallDto
    {
        public int Number { get; set; }
        public int RacksCount { get; set; }
        public int ShelvesCount { get; set; }
    }

    // DTO пункта выдачи
    public class ServicePointDto
    {
        public string Name { get; set; } = "";
        public ServicePointType PointType { get; set; }
        public LendingType? FundType { get; set; }
    }

    // DTO экземпляра: ссылки заменены ключами
    public class CopyDto
    {
        public string InventoryNumber { get; set; } = "";
        public string Cipher { get; set; } = "";
        public int Room { get; set; }
        public int Rack { get; set; }
        public int Shelf { get; set; }
        public bool OnlyReadingRoom { get; set; }
        public int LoanPeriodDays { get; set; }
    }

    // DTO выдачи: ссылки заменены ключами
    public class LoanDto
    {
        public string TicketNumber { get; set; } = "";
        public string InventoryNumber { get; set; } = "";
        public string ServicePointName { get; set; } = "";
        public DateOnly IssueDate { get; set; }
        public DateOnly DueDate { get; set; }
        public DateOnly? ReturnDate { get; set; }
    }

    // DTO заказа
    public class OrderDto
    {
        public string TicketNumber { get; set; } = "";
        public string Cipher { get; set; } = "";
        public DateOnly OrderDate { get; set; }
        public OrderStatus Status { get; set; }
    }

    // Корневой объект файла данных: все списки DTO и справочники
    public class LibraryData
    {
        public List<HallDto> Halls { get; set; } = new();
        public List<ServicePointDto> ServicePoints { get; set; } = new();
        public List<ReaderDto> Readers { get; set; } = new();
        public List<WorkDto> Works { get; set; } = new();
        public List<CopyDto> Copies { get; set; } = new();
        public List<LoanDto> Loans { get; set; } = new();
        public List<OrderDto> Orders { get; set; } = new();
        public Dictionary<string, List<string>> Dictionaries { get; set; } = new();
    }
}