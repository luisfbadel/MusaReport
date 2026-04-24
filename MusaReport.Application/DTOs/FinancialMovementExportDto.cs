using System;
using System.Collections.Generic;
using System.Text;

namespace MusaReport.Application.DTOs
{
    public class FinancialMovementExportDto
    {
        public DateTime Date { get; set; }
        public string Type { get; set; }
        public string Category { get; set; }
        public string Origin { get; set; }
        public decimal Value { get; set; }
        public string Observation { get; set; }
        public string Detail { get; set; }
    }
}
