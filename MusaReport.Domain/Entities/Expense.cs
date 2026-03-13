namespace MusaReport.Domain.Entities;

public sealed class Expense
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public DateOnly Date { get; set; }  
    public decimal Amount { get; set; }
    public string Category { get; set; } = ""; 
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; }
}