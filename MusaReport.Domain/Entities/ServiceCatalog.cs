namespace MusaReport.Domain.Entities;

public sealed class ServiceCatalog
{
    public Guid Id { get; init; } = Guid.NewGuid();

    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }        

    public int DurationMinutes { get; set; }        
    public decimal Price { get; set; }              

    public string? Category { get; set; }                     
    public bool IsActive { get; set; } = true;

    public override string ToString()
           => string.IsNullOrWhiteSpace(Category) ? Name : $"{Name} ({Category})";
}