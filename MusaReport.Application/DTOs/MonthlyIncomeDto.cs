using System;
using System.Collections.Generic;
using System.Text;

namespace MusaReport.Application.DTOs
{
    public class MonthlyIncomeDto
    {
        public string Month { get; set; } = string.Empty;
        public decimal Total { get; set; }
    }
}
