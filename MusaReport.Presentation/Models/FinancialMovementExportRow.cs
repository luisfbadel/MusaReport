using System;
using System.Collections.Generic;
using System.Text;

namespace MusaReport.Presentation.Models
{
    public class FinancialMovementExportRow
    {
        public string Date { get; set; }
        public string Type { get; set; }
        public string Category { get; set; }
        public string Origin { get; set; }
        public decimal Value { get; set; }
        public string Observation { get; set; }
        public string Detail { get; set; }
    }
}
