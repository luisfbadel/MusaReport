namespace MusaReport.Domain.Entities;

public sealed class ProfessionalCommissionPolicy
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public Guid ProfessionalId { get; set; }
    public Professional? Professional { get; set; }
    public decimal CommissionRate { get; set; }
    public DateOnly ValidFrom { get; set; }
    public DateOnly? ValidTo { get; set; } 
}