using MusaReport.Domain.Enums;

namespace MusaReport.Application.Models;

public sealed class CreateReportRequest
{
    public Guid ProfessionalId { get; set; }
    public Guid ClientId { get; set; }
    public List<Guid> ServiceCatalogIds { get; set; } = new();
    public List<CreateProductRequest> Products { get; set; } = new();
    public DateOnly ServiceDate { get; set; }
    public TimeOnly StartTime { get; set; }
    public PaymentMethod PaymentMethod { get; set; }
    public BookingSource BookingSource { get; set; }

}