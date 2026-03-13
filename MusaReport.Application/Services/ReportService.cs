using MusaReport.Application.Models;
using MusaReport.Application.Ports;
using MusaReport.Domain.Entities;

namespace MusaReport.Application.Services;

public sealed class ReportService
{
    private readonly IReportRepository _reports;
    private readonly IServiceCatalogRepository _services;
    private readonly IProfessionalCommissionPolicyRepository _commissionPolicies;

    public ReportService(
        IReportRepository reports,
        IServiceCatalogRepository services,
        IProfessionalCommissionPolicyRepository commissionPolicies)
    {
        _reports = reports;
        _services = services;
        _commissionPolicies = commissionPolicies;
    }

    public async Task CreateAsync(CreateReportRequest req, CancellationToken ct = default)
    {
        if (req.ProfessionalId == Guid.Empty) throw new ArgumentException("Profesional es obligatorio.");
        if (req.ClientId == Guid.Empty) throw new ArgumentException("Cliente es obligatorio.");
        if (req.ServiceCatalogIds is null || req.ServiceCatalogIds.Count == 0)
            throw new ArgumentException("Debe seleccionar al menos un servicio.");

        var policy = await _commissionPolicies.GetApplicableAsync(req.ProfessionalId, req.ServiceDate, ct);
        if (policy is null)
            throw new ArgumentException("El profesional no tiene comisión configurada para esa fecha.");

        var commissionRate = policy.CommissionRate;

        var selected = new List<ServiceCatalog>();
        foreach (var id in req.ServiceCatalogIds.Distinct())
        {
            var item = await _services.GetByIdAsync(id, ct);
            if (item is null) throw new ArgumentException("Uno de los servicios no existe.");

            if (item.DurationMinutes <= 0)
                throw new ArgumentException($"El servicio \"{item.Name}\" no tiene duración válida.");

            if (item.Price <= 0)
                throw new ArgumentException($"El servicio \"{item.Name}\" no tiene precio válido.");

            selected.Add(item);
        }

        var totalMinutes = selected.Sum(x => x.DurationMinutes);
        var totalValue = selected.Sum(x => x.Price);

        var newStart = req.StartTime;
        var newEnd = req.StartTime.AddMinutes(totalMinutes);

        var hasOverlap = await _reports.HasOverlapAsync(
            professionalId: req.ProfessionalId,
            date: req.ServiceDate,
            newStart: newStart,
            newEnd: newEnd,
            ct: ct);

        if (hasOverlap)
        {
            var conflict = await _reports.GetOverlapAsync(
                professionalId: req.ProfessionalId,
                date: req.ServiceDate,
                newStart: newStart,
                newEnd: newEnd,
                ct: ct);

            if (conflict is not null)
            {
                var busyFrom = Format12h(conflict.StartTime);
                var busyTo = Format12h(conflict.EndTime);

                var attemptedFrom = Format12h(newStart);
                var attemptedTo = Format12h(newEnd);

                throw new InvalidOperationException(
                    $"El profesional ya está ocupado el {req.ServiceDate:yyyy-MM-dd} de {busyFrom} a {busyTo}. " +
                    $"Intentaste agendar {attemptedFrom} - {attemptedTo}. " +
                    $"Solo puedes agendar después de {busyTo}.");
            }

            throw new InvalidOperationException(
                $"El profesional ya tiene un registro que se cruza con el horario {Format12h(newStart)} - {Format12h(newEnd)} para la fecha {req.ServiceDate:yyyy-MM-dd}.");
        }

        var entry = new ReportEntry
        {
            ProfessionalId = req.ProfessionalId,
            ClientId = req.ClientId,
            ServiceDate = req.ServiceDate,
            StartTime = newStart,
            EndTime = newEnd,
            TotalDurationMinutes = totalMinutes,
            TotalValue = totalValue,
            PaymentMethod = req.PaymentMethod,
            BookingSource = req.BookingSource,
            CreatedAt = DateTime.UtcNow,
            Services = selected.Select(s =>
            {
                var proShare = Math.Round(s.Price * commissionRate, 2, MidpointRounding.AwayFromZero);
                var localShare = s.Price - proShare;

                return new ReportEntryServiceCatalog
                {
                    ServiceCatalogId = s.Id,
                    ServiceNameSnapshot = s.Name,
                    DurationMinutesSnapshot = s.DurationMinutes,
                    PriceSnapshot = s.Price,

                    CommissionRateSnapshot = commissionRate,
                    ProfessionalShareSnapshot = proShare,
                    LocalShareSnapshot = localShare
                };
            }).ToList()
        };

        await _reports.AddAsync(entry, ct);
    }

    public Task<IReadOnlyList<ReportEntry>> GetByDateRangeAsync(DateOnly from, DateOnly to, CancellationToken ct = default)
        => _reports.GetByDateRangeAsync(from, to, ct);

    private static string Format12h(TimeOnly t)
    {
        var dt = DateTime.Today.Add(t.ToTimeSpan());
        return dt.ToString("h:mm tt")
            .Replace("AM", "a. m.")
            .Replace("PM", "p. m.");
    }
}