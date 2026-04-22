using MusaReport.Application.DTOs;
using MusaReport.Application.Ports;
using MusaReport.Domain.Enums;


namespace MusaReport.Application.Services
{
    public class FinancialSummaryService
    {
        private readonly IFinancialMovementRepository _repository;

        public FinancialSummaryService(IFinancialMovementRepository repository)
        {
            _repository = repository;
        }

        public async Task<FinancialSummaryDto> GetSummary(DateTime from, DateTime to)
        {
            var movements = await _repository.GetByDateRangeAsync(from, to);
            
            System.Diagnostics.Debug.WriteLine($"Movimientos encontrados: {movements.Count}");

            return new FinancialSummaryDto
            {
                TotalIncome = movements
                    .Where(x => x.Type == MovementType.Income)
                    .Sum(x => x.Amount),

                TotalCost = movements
                    .Where(x => x.Type == MovementType.Cost)
                    .Sum(x => x.Amount),

                TotalExpense = movements
                    .Where(x => x.Type == MovementType.Expense)
                    .Sum(x => x.Amount)
            };
        }
    }
}
