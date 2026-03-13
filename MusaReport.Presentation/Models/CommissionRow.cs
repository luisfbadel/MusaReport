using System;

namespace MusaReport.Presentation.Models;

public sealed class CommissionRow
{
    public DateTime Date { get; set; }
    public string DateText { get; set; } = "";
    public string StartTime { get; set; } = "";
    public string EndTime { get; set; } = "";
    public Guid ProfessionalId { get; set; }
    public string Professional { get; set; } = "";
    public Guid ClientId { get; set; }
    public string Client { get; set; } = "";
    public string ServiceName { get; set; } = "";
    public string PriceText { get; set; } = "";
    public decimal Price { get; set; }
    public string CommissionRateText { get; set; } = "";
    public decimal CommissionRate { get; set; }
    public string ProfessionalShareText { get; set; } = "";
    public decimal ProfessionalShare { get; set; }
    public string LocalShareText { get; set; } = "";
    public decimal LocalShare { get; set; }
}