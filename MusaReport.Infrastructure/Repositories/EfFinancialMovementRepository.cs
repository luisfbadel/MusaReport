using MusaReport.Application.Ports;
using MusaReport.Domain.Entities;
using MusaReport.Infrastructure.Storage;
using Microsoft.EntityFrameworkCore;

namespace MusaReport.Infrastructure.Repositories
{
    public class EfFinancialMovementRepository : IFinancialMovementRepository
    {
        private readonly MusaReportDbContext _context;

        public EfFinancialMovementRepository(MusaReportDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(FinancialMovement movement)
        {
            _context.FinancialMovements.Add(movement);
        }

        public async Task<List<FinancialMovement>> GetByMonthAsync(int year, int month)
        {
            return await _context.FinancialMovements
                .Where(x => x.Date.Year == year && x.Date.Month == month)
                .ToListAsync();
        }
        public async Task<List<FinancialMovement>> GetByDateRangeAsync(DateTime from, DateTime to)
        {
            return await _context.FinancialMovements
                .Where(x => x.Date >= from && x.Date < to)
                .ToListAsync();
        }
    }
}
