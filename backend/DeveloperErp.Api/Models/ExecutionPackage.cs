namespace DeveloperErp.Api.Models;

public enum EpType
{
    Производственный,
    Управленческий,
    Финансовый
}

public enum EpStatus
{
    План,
    ВРаботе,
    Блокирован,
    Риск,
    Завершен
}

public class ExecutionPackage
{
    public Guid Id { get; set; }
    public string КодЕР { get; set; } = string.Empty;
    public string Название { get; set; } = string.Empty;
    public EpType ТипЕР { get; set; }
    public EpStatus Статус { get; set; }
    public DateOnly PlannedStart { get; set; }
    public DateOnly PlannedFinish { get; set; }
    public DateOnly? ActualStart { get; set; }
    public DateOnly? ActualFinish { get; set; }
    public decimal ПлановаяСумма { get; set; }
    public decimal ФактическаяСумма { get; set; }
    public string ИсточникФинансирования { get; set; } = string.Empty;
    public decimal? ПроцентнаяСтавка { get; set; }
    public Guid? РодительскийЕрId { get; set; }
    public Guid? ПредшественникЕрId { get; set; }
    public Guid? СвязанныйПроизводственныйЕрId { get; set; }
    public decimal ВлияниеНаДенежныйПоток { get; set; }

    public ExecutionPackage? РодительскийЕр { get; set; }
    public ICollection<ExecutionPackage> ДочерниеЕр { get; set; } = new List<ExecutionPackage>();
}
