using MusaReport.Domain.Entities;
using MusaReport.Domain.Enums;
using MusaReport.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Text;

namespace MusaReport.Domain.Services
{
    public class FinancialCalculator
    {
        public FinancialSummary Calculate(IEnumerable<FinancialMovement> movements)
        {
            var income = movements
                .Where(x => x.Type == MovementType.Income)
                .Sum(x => x.Amount);

            var cost = movements
                .Where(x => x.Type == MovementType.Cost)
                .Sum(x => x.Amount);

            var expenses = movements
                .Where(x => x.Type == MovementType.Expense)
                .Sum(x => x.Amount);

            return new FinancialSummary(income, cost, expenses);
        }
    }
}
