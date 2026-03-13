namespace MusaReport.Domain.Entities;

public class ReportEntryServiceCatalog
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public Guid ReportEntryId { get; set; }
    public ReportEntry? ReportEntry { get; set; }
    public Guid ServiceCatalogId { get; set; }
    public string ServiceNameSnapshot { get; set; } = string.Empty;
    public int DurationMinutesSnapshot { get; set; }
    public decimal PriceSnapshot { get; set; }
    public decimal CommissionRateSnapshot { get; set; } 
    public decimal ProfessionalShareSnapshot { get; set; } 
    public decimal LocalShareSnapshot { get; set; }
}