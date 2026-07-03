using MusaReport.Application.Ports;
using MusaReport.Domain.Entities;
using MusaReport.Infrastructure.Storage;

public class EfExpenseRepository : IExpenseRepository
{
    private readonly MusaReportDbContext _context;

    public EfExpenseRepository(MusaReportDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(Expense expense)
    {
        await _context.Set<Expense>().AddAsync(expense);
    }
}