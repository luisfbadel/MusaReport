using MusaReport.Domain.Enums;

namespace MusaReport.Domain.Entities;

public sealed class Expense
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public DateTime Date { get; set; }
    public decimal Amount { get; set; }
    public Guid ExpenseCategoryId { get; set; }
    public ExpenseCategory ExpenseCategory { get; set; } = null!;
    public string Observation { get; set; } = string.Empty;
    public MovementType Type { get; set; }
}