using MusaReport.Application.Models;
using MusaReport.Application.Ports;
using MusaReport.Domain.Entities;

namespace MusaReport.Application.Services;

public sealed class ReportService
{
    private readonly IReportRepository _reports;
    private readonly IProfessionalRepository _professionals;
    private readonly IClientRepository _clients;
    private readonly IServiceCatalogRepository _services;

    public ReportService(
        IReportRepository reports,
        IProfessionalRepository professionals,
        IClientRepository clients,
        IServiceCatalogRepository services)
    {
        _reports = reports;
        _professionals = professionals;
        _clients = clients;
        _services = services;
    }

    public async Task CreateAsync(CreateReportRequest req, CancellationToken ct = default)
    {
        if (req.ProfessionalId == Guid.Empty)
            throw new ArgumentException("Selecciona un profesional.");

        if (req.ClientId == Guid.Empty)
            throw new ArgumentException("Selecciona un cliente.");

        if (req.ServiceCatalogIds is null || req.ServiceCatalogIds.Count == 0)
            throw new ArgumentException("Selecciona al menos un servicio.");

        var pro = await _professionals.GetByIdAsync(req.ProfessionalId, ct);
        if (pro is null)
            throw new ArgumentException("El profesional seleccionado no existe.");

        var cli = await _clients.GetByIdAsync(req.ClientId, ct);
        if (cli is null)
            throw new ArgumentException("El cliente seleccionado no existe.");

        var snapshots = new List<ReportEntryServiceCatalog>();

        int totalMinutes = 0;
        decimal totalValue = 0;

        foreach (var serviceId in req.ServiceCatalogIds.Distinct())
        {
            var s = await _services.GetByIdAsync(serviceId, ct);
            if (s is null)
                throw new ArgumentException("Uno de los servicios seleccionados no existe.");

            if (s.DurationMinutes <= 0)
                throw new ArgumentException($"El servicio \"{s.Name}\" no tiene duración válida.");

            if (s.Price <= 0)
                throw new ArgumentException($"El servicio \"{s.Name}\" no tiene precio válido.");

            totalMinutes += s.DurationMinutes;
            totalValue += s.Price;

            snapshots.Add(new ReportEntryServiceCatalog
            {
                ServiceCatalogId = s.Id,
                ServiceNameSnapshot = s.Name,
                DurationMinutesSnapshot = s.DurationMinutes,
                PriceSnapshot = s.Price
            });
        }

        var end = req.StartTime.AddMinutes(totalMinutes);

        var entry = new ReportEntry
        {
            ProfessionalId = req.ProfessionalId,
            ClientId = req.ClientId,

            ServiceDate = req.ServiceDate,
            StartTime = req.StartTime,
            EndTime = end,

            TotalDurationMinutes = totalMinutes,
            TotalValue = totalValue,

            PaymentMethod = req.PaymentMethod,
            BookingSource = req.BookingSource,

            CreatedAt = DateTime.Now,
            Services = snapshots
        };

        await _reports.AddAsync(entry, ct);
    }

    public Task<IReadOnlyList<ReportEntry>> GetByRangeAsync(DateOnly from, DateOnly to, CancellationToken ct = default)
        => _reports.GetByDateRangeAsync(from, to, ct);
}
