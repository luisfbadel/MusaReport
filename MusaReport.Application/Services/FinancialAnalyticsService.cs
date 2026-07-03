using MusaReport.Application.DTOs;
using MusaReport.Application.Ports;
using MusaReport.Domain.Enums;

namespace MusaReport.Application.Services
{
    public class FinancialAnalyticsService
    {
        private readonly IFinancialMovementRepository _repository;
        private readonly IReportRepository _reportRepository;
        private readonly IProfessionalRepository _professionalRepository;
        private readonly IClientRepository _clientRepository;

        public FinancialAnalyticsService(IFinancialMovementRepository repository,
                IReportRepository reportRepository,
                IProfessionalRepository professionalRepository,
                IClientRepository clientRepository)
        {
            _repository = repository;
            _reportRepository = reportRepository;
            _professionalRepository = professionalRepository;
            _clientRepository = clientRepository;
        }

        public async Task<List<MonthlyIncomeDto>> GetMonthlyIncome(DateTime from, DateTime to)
        {
            var data = await _repository.GetByDateRangeAsync(from, to);

            var result = data
                .Where(x => x.Type == MovementType.Income)
                .GroupBy(x => new { x.Date.Year, x.Date.Month })
                .Select(g => new MonthlyIncomeDto
                {
                    Month = $"{g.Key.Month:00}/{g.Key.Year}",
                    Total = g.Sum(x => x.Amount)
                })
                .OrderBy(x => x.Month)
                .ToList();

            return result;
        }

        public async Task<List<TopEmployeeDto>> GetTopEmployees(DateTime from, DateTime to)
        {
            var reports = await _reportRepository.GetByDateRangeAsync(
                DateOnly.FromDateTime(from),
                DateOnly.FromDateTime(to)
            );
            var professionals = await _professionalRepository.GetAllAsync();

            var result = reports
                .GroupBy(r => r.ProfessionalId)
                .Select(g =>
                {
                    var totalServices = g.Sum(r => r.Services.Sum(s => s.PriceSnapshot));
                    var totalProducts = g.Sum(r => r.Products.Sum(p => p.TotalValue));

                    var total = totalServices + totalProducts;

                    var prof = professionals.FirstOrDefault(p => p.Id == g.Key);

                    return new TopEmployeeDto
                    {
                        Name = prof?.FullName ?? "Sin nombre",
                        Total = total
                    };
                })
                .OrderByDescending(x => x.Total)
                .Take(5)
                .ToList();

            return result;
        }

        public async Task<decimal> GetMonthlyGrowth()
        {
            var now = DateTime.Now;

            var startCurrent = new DateTime(now.Year, now.Month, 1);
            var startPrevious = startCurrent.AddMonths(-1);

            var endPrevious = startCurrent.AddDays(-1);
            var endCurrent = startCurrent.AddMonths(1).AddDays(-1);

            var movements = await _repository.GetByDateRangeAsync(startPrevious, endCurrent);

            var current = movements
                .Where(x => x.Type == MovementType.Income &&
                            x.Date >= startCurrent &&
                            x.Date <= endCurrent)
                .Sum(x => x.Amount);

            var previous = movements
                .Where(x => x.Type == MovementType.Income &&
                            x.Date >= startPrevious &&
                            x.Date <= endPrevious)
                .Sum(x => x.Amount);

            if (previous == 0)
                return 0;

            var growth = ((current - previous) / previous) * 100;

            return Math.Round(growth, 1);
        }

        public async Task<decimal> GetCurrentMonthIncome()
        {
            var now = DateTime.Now;
            var start = new DateTime(now.Year, now.Month, 1);
            var end = start.AddMonths(1).AddDays(-1);

            var movements = await _repository.GetByDateRangeAsync(start, end);

            return movements
                .Where(x => x.Type == MovementType.Income)
                .Sum(x => x.Amount);
        }

        public async Task<(string Name, decimal Total)?> GetTopEmployeeCurrentMonth()
        {
            var now = DateTime.Now;
            var start = new DateTime(now.Year, now.Month, 1);
            var end = start.AddMonths(1).AddDays(-1);

            // Reutiliza tu método existente (si ya tienes uno similar)
            var data = await GetTopEmployees(start, end);

            var top = data
                .OrderByDescending(x => x.Total)
                .FirstOrDefault();

            if (top == null || top.Total == 0)
                return null;

            return (top.Name, top.Total);
        }

        public async Task<(string Name, decimal Total)?> GetTopClientCurrentMonth()
        {
            var now = DateTime.Now;

            var start = new DateTime(now.Year, now.Month, 1);
            var end = start.AddMonths(1).AddDays(-1);

            var entries = await _reportRepository.GetByDateRangeAsync(
                DateOnly.FromDateTime(start),
                DateOnly.FromDateTime(end)
            );

            var grouped = entries
                .GroupBy(x => x.ClientId)
                .Select(g => new
                {
                    ClientId = g.Key,
                    Total = g.Sum(x => x.TotalValue)
                })
                .OrderByDescending(x => x.Total)
                .FirstOrDefault();

            if (grouped == null || grouped.Total == 0)
                return null;

            // 🔥 obtener nombre del cliente
            var client = await _clientRepository.GetByIdAsync(grouped.ClientId);

            return (client?.FullName ?? "Cliente", grouped.Total);
        }
    }
}