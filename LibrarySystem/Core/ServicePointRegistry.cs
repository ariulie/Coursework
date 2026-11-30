using System;
using System.Collections.Generic;
using System.Linq;
using LibrarySystem.Models;
namespace LibrarySystem.Core
{
    // Класс реестра пунктов выдачи
    public class ServicePointRegistry
    {
        // Внутреннее хранилище пунктов выдачи
        private readonly Repository<ServicePoint> _points = new();

        // Журнал выдач нужен для проверки, что через удаляемый пункт не оформлялись выдачи
        private readonly LoanLog _loans;

        // Конструктор: принимает журнал выдач
        public ServicePointRegistry(LoanLog loans)
        {
            _loans = loans ?? throw new ArgumentException("Журнал выдач не может быть пустым.");
        }

        // Метод добавления пункта выдачи с проверкой уникальности названия (без учёта регистра)
        public void Add(ServicePoint point)
        {
            if (point is null)
                throw new ArgumentException("Пункт выдачи не может быть пустым.");
            if (_points.GetAll().Any(p => string.Equals(p.Name, point.Name, StringComparison.OrdinalIgnoreCase)))
                throw new LibraryException($"Пункт выдачи \"{point.Name}\" уже существует.");
            _points.Add(point);
        }

        // Метод удаления пункта выдачи
        public void Remove(ServicePoint point)
        {
            if (point is null)
                throw new ArgumentException("Пункт выдачи не может быть пустым.");
            if (_loans.GetAll().Any(l => l.ServicePoint == point))
                throw new LibraryException($"Нельзя удалить пункт \"{point.Name}\": через него оформлены выдачи.");
            _points.Remove(point);
        }

        // Метод получения всех пунктов выдачи
        public List<ServicePoint> GetAll()
        {
            return _points.GetAll();
        }
    }
}
