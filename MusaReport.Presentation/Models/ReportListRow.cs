using System;

namespace MusaReport.Presentation.Models;

public sealed class ReportListRow
{
    public DateTime Date { get; set; } 
    public string DateText { get; set; } = "";

    public string Professional { get; set; } = "";
    public string Client { get; set; } = "";

    public string Services { get; set; } = "";

    public string StartTime { get; set; } = "";
    public string EndTime { get; set; } = "";

    public string Duration { get; set; } = "";
    public string TotalValue { get; set; } = "";

    public string PaymentMethod { get; set; } = "";
    public string BookingSource { get; set; } = "";
}