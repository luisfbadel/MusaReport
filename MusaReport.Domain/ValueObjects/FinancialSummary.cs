using System;
using System.Collections.Generic;
using System.Text;

namespace MusaReport.Domain.ValueObjects
{
    public class FinancialSummary
    {
        public decimal TotalIncome { get; }
        public decimal TotalCost { get; }
        public decimal TotalExpenses { get; }

        public decimal GrossProfit => TotalIncome - TotalCost;

        public decimal NetProfit => GrossProfit - TotalExpenses;

        public FinancialSummary(decimal income, decimal cost, decimal expenses)
        {
            TotalIncome = income;
            TotalCost = cost;
            TotalExpenses = expenses;
        }
    }
}