using MusaReport.Domain.Entities;
using MusaReport.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MusaReport.Presentation.Models;

public sealed class ReportListRow
{
    public DateTime Date { get; set; }
    public string DateText { get; set; } = "";

    public string Professional { get; set; } = "";
    public string Client { get; set; } = "";
    public string Services { get; set; } = "";
    public string Products { get; set; } = "";
    public string StartTime { get; set; } = "";
    public string EndTime { get; set; } = "";

    public string Duration { get; set; } = "";
    public string TotalValue { get; set; } = "";

    public string PaymentMethod { get; set; } = "";
    public string BookingSource { get; set; } = "";

    public Guid ProfessionalId { get; set; }
    public Guid ClientId { get; set; }

    public PaymentMethod PaymentMethodEnum { get; set; }
    public decimal TotalValueDecimal { get; set; }
}