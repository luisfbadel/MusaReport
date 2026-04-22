using MusaReport.Application.Ports;
using MusaReport.Domain.Entities;
using MusaReport.Infrastructure.Storage;
using Microsoft.EntityFrameworkCore;

namespace MusaReport.Infrastructure.Repositories
{
    public class EfExpenseCategoryRepository : IExpenseCategoryRepository
    {
        private readonly MusaReportDbContext _context;

        public EfExpenseCategoryRepository(MusaReportDbContext context)
        {
            _context = context;
        }

        public async Task<List<ExpenseCategory>> GetActiveAsync()
        {
            return await _context.ExpenseCategories
                .Where(x => x.IsActive)
                .OrderBy(x => x.Name)
                .ToListAsync();
        }
        public async Task AddAsync(ExpenseCategory category)
        {
            await _context.ExpenseCategories.AddAsync(category);
            await _context.SaveChangesAsync();
        }

        public async Task<ExpenseCategory> GetByNameAsync(string name)
        {
            return await _context.ExpenseCategories
                .FirstAsync(x => x.Name == name && x.IsActive);
        }
        public async Task<List<ExpenseCategory>> GetAllAsync()
        {
            return await _context.ExpenseCategories
                .Where(x => x.IsActive)
                .ToListAsync();
        }
    }
}
