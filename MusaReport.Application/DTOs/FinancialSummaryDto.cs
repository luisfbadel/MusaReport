using System;
using System.Collections.Generic;
using System.Text;

namespace MusaReport.Application.DTOs
{
    public class FinancialSummaryDto
    {
        public decimal TotalIncome { get; set; }
        public decimal TotalCost { get; set; }
        public decimal TotalExpense { get; set; }

        public decimal GrossProfit =>
            TotalIncome - TotalCost;

        public decimal NetProfit =>
            TotalIncome - TotalCost - TotalExpense;
    }
}
