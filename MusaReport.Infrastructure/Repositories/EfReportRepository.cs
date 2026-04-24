using Microsoft.EntityFrameworkCore;
using MusaReport.Application.Ports;
using MusaReport.Domain.Entities;
using MusaReport.Infrastructure.Storage;

namespace MusaReport.Infrastructure.Repositories;

public sealed class EfReportRepository : IReportRepository
{
    private readonly MusaReportDbContext _db;

    public EfReportRepository(MusaReportDbContext db) => _db = db;

    public async Task AddAsync(ReportEntry entry, CancellationToken ct = default)
    {
        _db.ReportEntries.Add(entry);
    }

    public async Task<IReadOnlyList<ReportEntry>> GetByDateRangeAsync(
        DateOnly from,
        DateOnly to,
        CancellationToken ct = default)
    {
        return await _db.ReportEntries
            .AsNoTracking()
            .AsSplitQuery() // ESTE ES EL FIX REAL
            .Include(x => x.Services)
            .Include(x => x.Products)
            .Where(x => x.ServiceDate >= from && x.ServiceDate <= to)
            .OrderByDescending(x => x.ServiceDate)
            .ThenByDescending(x => x.StartTime)
            .ToListAsync(ct);
    }

    public async Task<bool> HasOverlapAsync(Guid professionalId, DateOnly date, TimeOnly newStart, TimeOnly newEnd, CancellationToken ct = default)
        => await _db.ReportEntries
            .AsNoTracking()
            .AnyAsync(x =>
                x.ProfessionalId == professionalId &&
                x.ServiceDate == date &&
                newStart <= x.EndTime &&
                newEnd >= x.StartTime,
                ct);

    public async Task<ReportEntry?> GetOverlapAsync(Guid professionalId, DateOnly date, TimeOnly newStart, TimeOnly newEnd, CancellationToken ct = default)
        => await _db.ReportEntries
            .AsNoTracking()
            .AsSplitQuery()
            .Include(x => x.Services)
            .Include(x => x.Products)
            .Where(x =>
                x.ProfessionalId == professionalId &&
                x.ServiceDate == date &&
                newStart <= x.EndTime &&
                newEnd >= x.StartTime)
            .OrderBy(x => x.StartTime)
            .FirstOrDefaultAsync(ct);

    public async Task<ReportEntry?> GetByIdAsync(Guid id)
    {
        return await _db.ReportEntries
            .AsNoTracking()
            .AsSplitQuery()
            .Include(x => x.Services)
            .Include(x => x.Products)
            .FirstOrDefaultAsync(x => x.Id == id);
    }
}