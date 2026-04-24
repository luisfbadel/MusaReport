using MusaReport.Domain.Entities;

namespace MusaReport.Application.Ports;

public interface IReportRepository
{
    Task AddAsync(ReportEntry entry, CancellationToken ct = default);

    Task<IReadOnlyList<ReportEntry>> GetByDateRangeAsync(
        DateOnly from,
        DateOnly to,
        CancellationToken ct = default);

    Task<bool> HasOverlapAsync(
        Guid professionalId,
        DateOnly date,
        TimeOnly newStart,
        TimeOnly newEnd,
        CancellationToken ct = default);

    Task<ReportEntry?> GetOverlapAsync(
        Guid professionalId,
        DateOnly date,
        TimeOnly newStart,
        TimeOnly newEnd,
        CancellationToken ct = default);

    Task<ReportEntry?> GetByIdAsync(Guid id);
}