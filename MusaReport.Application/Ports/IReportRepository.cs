using MusaReport.Domain.Entities;

namespace MusaReport.Application.Ports;

public interface IReportRepository
{
    Task AddAsync(ReportEntry entry, CancellationToken ct = default);
    Task<IReadOnlyList<ReportEntry>> GetByDateRangeAsync(DateOnly from, DateOnly to, CancellationToken ct = default);
}