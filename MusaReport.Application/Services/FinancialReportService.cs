using MusaReport.Application.DTOs;
using MusaReport.Application.Ports;
using MusaReport.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace MusaReport.Application.Services
{
    public class FinancialReportService
    {
        private readonly IFinancialMovementRepository _repository;

        public FinancialReportService(IFinancialMovementRepository repository)
        {
            _repository = repository;
        }

        public async Task<FinancialSummaryDto> GetMonthlySummary(int year, int month)
        {
            var movements = await _repository.GetByMonthAsync(year, month);

            var income = movements
                .Where(x => x.Type == MovementType.Income)
                .Sum(x => x.Amount);

            var cost = movements
                .Where(x => x.Type == MovementType.Cost)
                .Sum(x => x.Amount);

            var expenses = movements
                .Where(x => x.Type == MovementType.Expense)
                .Sum(x => x.Amount);

            return new FinancialSummaryDto
            {
                TotalIncome = income,
                TotalCost = cost,
                TotalExpense = expenses
            };
        }
    }
}
