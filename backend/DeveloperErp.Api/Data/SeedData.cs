using DeveloperErp.Api.Models;

namespace DeveloperErp.Api.Data;

public static class SeedData
{
    public static void Apply(AppDbContext db)
    {
        if (db.ExecutionPackages.Any()) return;

        var prod = new ExecutionPackage
        {
            Id = Guid.NewGuid(),
            КодЕР = "PRD-001",
            Название = "Монолитный каркас корпуса A",
            ТипЕР = EpType.Производственный,
            Статус = EpStatus.ВРаботе,
            PlannedStart = new DateOnly(2026, 1, 10),
            PlannedFinish = new DateOnly(2026, 5, 25),
            ActualStart = new DateOnly(2026, 1, 12),
            ПлановаяСумма = 420_000_000,
            ФактическаяСумма = 446_000_000,
            ИсточникФинансирования = "Собственные средства",
            ВлияниеНаДенежныйПоток = -38_000_000
        };

        var fin = new ExecutionPackage
        {
            Id = Guid.NewGuid(),
            КодЕР = "FIN-014",
            Название = "Транш проектного финансирования #2",
            ТипЕР = EpType.Финансовый,
            Статус = EpStatus.Риск,
            PlannedStart = new DateOnly(2026, 3, 1),
            PlannedFinish = new DateOnly(2026, 3, 30),
            ActualStart = new DateOnly(2026, 3, 5),
            ПлановаяСумма = 700_000_000,
            ФактическаяСумма = 700_000_000,
            ИсточникФинансирования = "Банк Развития",
            ПроцентнаяСтавка = 20.5m,
            СвязанныйПроизводственныйЕрId = prod.Id,
            ВлияниеНаДенежныйПоток = 700_000_000
        };

        var mgmt = new ExecutionPackage
        {
            Id = Guid.NewGuid(),
            КодЕР = "MGT-007",
            Название = "Согласование изменений фасадных решений",
            ТипЕР = EpType.Управленческий,
            Статус = EpStatus.Блокирован,
            PlannedStart = new DateOnly(2026, 2, 5),
            PlannedFinish = new DateOnly(2026, 2, 28),
            ActualStart = new DateOnly(2026, 2, 6),
            ПлановаяСумма = 12_000_000,
            ФактическаяСумма = 14_500_000,
            ИсточникФинансирования = "OPEX девелопера",
            ПредшественникЕрId = fin.Id,
            СвязанныйПроизводственныйЕрId = prod.Id,
            ВлияниеНаДенежныйПоток = -6_000_000
        };

        db.ExecutionPackages.AddRange(prod, fin, mgmt);

        db.ArchitectureElements.AddRange(new[]
        {
            new ArchitectureElement { Id = Guid.NewGuid(), ArchimateId = "id-fade54fc-bc96-4a96-8e53-9909dff50e0e", Имя = "Investment Management", Тип = "BusinessProcess" },
            new ArchitectureElement { Id = Guid.NewGuid(), ArchimateId = "id-3884bf3b-8f38-4ca2-982a-671fdf4ae825", Имя = "Construction Delivery", Тип = "BusinessProcess" },
            new ArchitectureElement { Id = Guid.NewGuid(), ArchimateId = "id-1f98d9b6-c65a-4943-8055-b12e4313b528", Имя = "ERP (Finance/Procurement)", Тип = "ApplicationComponent" }
        });

        db.ArchitectureRelationships.AddRange(new[]
        {
            new ArchitectureRelationship
            {
                Id = Guid.NewGuid(),
                ArchimateId = "id-86af5ec7-2e59-4ec6-bbfe-11df747bcfe8",
                ТипСвязи = "Serving",
                SourceArchimateId = "id-1f98d9b6-c65a-4943-8055-b12e4313b528",
                TargetArchimateId = "id-fade54fc-bc96-4a96-8e53-9909dff50e0e"
            }
        });

        db.SaveChanges();
    }
}
