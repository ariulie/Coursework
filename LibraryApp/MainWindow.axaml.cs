using System;
using Avalonia.Controls;
using Avalonia.Interactivity;
using LibrarySystem.Core;
using LibrarySystem.Data;
using LibrarySystem.Models;

namespace LibraryApp;

public partial class MainWindow : Window
{
    // Библиотека — поле класса, чтобы все методы окна видели одни и те же данные
    private Library _library = null!;
    private const string DataPath = "library.json";

    public MainWindow()
    {
        InitializeComponent(); // загружает разметку из .axaml
        LoadLibrary();
        ReadersList.ItemsSource = _library.Readers.GetAll();
    }

    // Загрузка данных при старте окна
    private void LoadLibrary()
    {
        try
        {
            _library = DataStorage.Load(DataPath, out string? warning);
            StatusText.Text = warning ?? $"Загружено читателей: {_library.Readers.Count}";
        }
        catch (Exception ex)
        {
            // Если файл недоступен сообщаем и работаем с новой пустой библиотекой
            _library = new Library();
            StatusText.Text = "Не удалось прочитать файл: " + ex.Message;
        }

        // Демо-данные
        if (_library.Readers.Count == 0)
        {
            DateOnly reg = DateOnly.FromDateTime(DateTime.Today).AddDays(-10);
            _library.AddReader(new Student(ReaderCategory.Student, "Анна", "Смирнова", "Игоревна",
                "1001", reg, null, "АВТФ", "АП-526"));
            _library.AddReader(new Teacher("Олег", "Петров", "Сергеевич",
                "1003", reg, null, "Кафедра АСУ", "Доцент", "к.т.н.", "Доцент"));
            StatusText.Text = "Файл данных пуст — созданы демо-читатели";
        }
    }

    // Кнопка "Найти": отдаём списку результат поиска
    private void OnSearchClick(object? sender, RoutedEventArgs e)
    {
        ReadersList.ItemsSource = _library.Readers.Search(SearchBox.Text ?? "");
    }

    // Кнопка "Показать всех": очищаем поиск и показываем весь список
    private void OnShowAllClick(object? sender, RoutedEventArgs e)
    {
        SearchBox.Text = "";
        ReadersList.ItemsSource = _library.Readers.GetAll();
    }

    // Выбор строки в списке: показываем, кто выбран
    private void OnReaderSelected(object? sender, SelectionChangedEventArgs e)
    {
        if (ReadersList.SelectedItem is Reader r)
            StatusText.Text = $"Выбран(а): {r.FullName} (билет {r.TicketNumber})";
    }
}