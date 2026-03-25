using MusaReport.Domain.Enums;

namespace MusaReport.Domain.Entities;

public sealed class ReportEntry
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public Guid ProfessionalId { get; set; }
    public Guid ClientId { get; set; }
    public DateOnly ServiceDate { get; set; }
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }
    public int TotalDurationMinutes { get; set; }
    public decimal TotalValue { get; set; }
    public PaymentMethod PaymentMethod { get; set; }
    public BookingSource BookingSource { get; set; }
    public DateTime CreatedAt { get; set; }

    public List<ReportEntryServiceCatalog> Services { get; set; } = new();
    public ICollection<ReportEntryProductCatalog> Products { get; set; } = new List<ReportEntryProductCatalog>();
}