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
        await _db.SaveChangesAsync(ct);
    }

    public async Task<IReadOnlyList<ReportEntry>> GetByDateRangeAsync(DateOnly from, DateOnly to, CancellationToken ct = default)
        => await _db.ReportEntries
            .AsNoTracking()
            .Include(x => x.Services)
            .Where(x => x.ServiceDate >= from && x.ServiceDate <= to)
            .OrderByDescending(x => x.ServiceDate)
            .ThenByDescending(x => x.StartTime)
            .ToListAsync(ct);

    public Task<bool> HasOverlapAsync(Guid professionalId, DateOnly date, TimeOnly newStart, TimeOnly newEnd, CancellationToken ct = default)
        => _db.ReportEntries
            .AsNoTracking()
            .AnyAsync(x =>
                x.ProfessionalId == professionalId &&
                x.ServiceDate == date &&
                x.StartTime < newEnd &&
                x.EndTime > newStart,
                ct);
}