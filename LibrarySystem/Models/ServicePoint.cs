using System;

namespace LibrarySystem.Models
{
    // Класс пункта выдачи — абонемент или читальный зал
    public class ServicePoint
    {
        // Поле для хранения названия пункта выдачи
        private string _name = "";

        // Поле для хранения типа пункта (абонемент или читальный зал)
        private ServicePointType _pointType;

        // Поле для хранения вида фонда (только для абонементов, для читальных залов — null)
        private LendingType? _fundType;

        // Свойство названия пункта выдачи (изменяется только в конструкторе)
        public string Name
        {
            get { return _name; }
            set { _name = Validator.ValidateRequiredText(value, "Название пункта выдачи"); }
        }

        // Свойство типа пункта (абонемент или читальный зал)
        public ServicePointType PointType
        {
            get { return _pointType; }
            private set { _pointType = value; }
        }

        // Свойство вида фонда (nullable: заполнено только для абонементов)
        public LendingType? FundType
        {
            get { return _fundType; }
            private set { _fundType = value; }
        }

        // Свойство русского названия вида фонда 
        public string FundTypeName => _fundType.HasValue ? LendingTypeName(_fundType.Value) : "";

        // Конструктор для абонементов: принимает название и вид фонда
        public ServicePoint(string name, LendingType lendingType)
        {
            Name = name;
            PointType = ServicePointType.Lending;
            FundType = lendingType;
        }

        // Конструктор для читальных залов: принимает только название
        public ServicePoint(string name)
        {
            Name = name;
            PointType = ServicePointType.ReadingRoom;
            FundType = null;
        }

        // Приватный метод для получения русского названия вида фонда
        private static string LendingTypeName(LendingType t) => t switch
        {
            LendingType.Scientific => "научная литература",
            LendingType.Educational => "учебная литература",
            LendingType.Fiction => "художественная литература",
            _ => ""
        };

        // Переопределение ToString для отображения информации о пункте выдачи
        public override string ToString()
        {
            string typeRu = _pointType == ServicePointType.Lending ? "Абонемент" : "Читальный зал";
            string lendingStr = _fundType.HasValue ? $" ({LendingTypeName(_fundType.Value)})" : "";
            return $"{typeRu}: {Name}{lendingStr}";
        }
    }
}