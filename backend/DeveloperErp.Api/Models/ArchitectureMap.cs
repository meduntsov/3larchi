namespace DeveloperErp.Api.Models;

public class ArchitectureElement
{
    public Guid Id { get; set; }
    public string ArchimateId { get; set; } = string.Empty;
    public string Имя { get; set; } = string.Empty;
    public string Тип { get; set; } = string.Empty;
}

public class ArchitectureRelationship
{
    public Guid Id { get; set; }
    public string ArchimateId { get; set; } = string.Empty;
    public string ТипСвязи { get; set; } = string.Empty;
    public string SourceArchimateId { get; set; } = string.Empty;
    public string TargetArchimateId { get; set; } = string.Empty;
}
