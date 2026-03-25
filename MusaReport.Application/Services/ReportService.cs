using MusaReport.Application.Models;
using MusaReport.Application.Ports;
using MusaReport.Domain.Entities;

namespace MusaReport.Application.Services;

public sealed class ReportService
{
    private readonly IReportRepository _reports;
    private readonly IServiceCatalogRepository _services;
    private readonly IProfessionalCommissionPolicyRepository _commissionPolicies;
    private readonly IProductCatalogRepository _products;

    public ReportService(
        IReportRepository reports,
        IServiceCatalogRepository services,
        IProductCatalogRepository products,
        IProfessionalCommissionPolicyRepository commissionPolicies)
    {
        _reports = reports;
        _services = services;
        _products = products;
        _commissionPolicies = commissionPolicies;
    }

    public async Task CreateAsync(CreateReportRequest req, CancellationToken ct = default)
    {
        if (req.ProfessionalId == Guid.Empty) throw new ArgumentException("Profesional es obligatorio.");
        if (req.ClientId == Guid.Empty) throw new ArgumentException("Cliente es obligatorio.");

        // NUEVO: permitir servicios o productos
        if ((req.ServiceCatalogIds is null || req.ServiceCatalogIds.Count == 0) &&
            (req.Products is null || req.Products.Count == 0))
        {
            throw new ArgumentException("Debe agregar al menos un servicio o un producto.");
        }

        var policy = await _commissionPolicies.GetApplicableAsync(req.ProfessionalId, req.ServiceDate, ct);
        if (policy is null)
            throw new ArgumentException("El profesional no tiene comisión configurada para esa fecha.");

        var commissionRate = policy.CommissionRate;

        // =========================
        // 🔹 SERVICIOS
        // =========================
        var selectedServices = new List<ServiceCatalog>();

        if (req.ServiceCatalogIds is not null && req.ServiceCatalogIds.Any())
        {
            foreach (var id in req.ServiceCatalogIds.Distinct())
            {
                var item = await _services.GetByIdAsync(id, ct);
                if (item is null) throw new ArgumentException("Uno de los servicios no existe.");

                if (item.DurationMinutes <= 0)
                    throw new ArgumentException($"El servicio \"{item.Name}\" no tiene duración válida.");

                if (item.Price <= 0)
                    throw new ArgumentException($"El servicio \"{item.Name}\" no tiene precio válido.");

                selectedServices.Add(item);
            }
        }

        var totalMinutes = selectedServices.Sum(x => x.DurationMinutes);
        var totalServicesValue = selectedServices.Sum(x => x.Price);

        // =========================
        // 🔹 PRODUCTOS
        // =========================
        var selectedProducts = new List<(ProductCatalog product, int quantity)>();

        if (req.Products is not null && req.Products.Any())
        {
            foreach (var p in req.Products)
            {
                var product = await _products.GetByIdAsync(p.ProductId, ct);

                if (product is null)
                    throw new ArgumentException("Uno de los productos no existe.");

                if (product.Price <= 0)
                    throw new ArgumentException($"El producto \"{product.Name}\" no tiene precio válido.");

                if (p.Quantity <= 0)
                    throw new ArgumentException($"Cantidad inválida para \"{product.Name}\".");

                selectedProducts.Add((product, p.Quantity));
            }
        }

        var totalProductsValue = selectedProducts.Sum(x => x.product.Price * x.quantity);

        // =========================
        // 🔹 TIEMPOS (solo servicios afectan agenda)
        // =========================
        var newStart = req.StartTime;
        var newEnd = req.StartTime.AddMinutes(totalMinutes);

        if (totalMinutes > 0)
        {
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
        }

        // =========================
        // 🔹 CREAR ENTRY
        // =========================
        var entry = new ReportEntry
        {
            ProfessionalId = req.ProfessionalId,
            ClientId = req.ClientId,
            ServiceDate = req.ServiceDate,
            StartTime = newStart,
            EndTime = newEnd,
            TotalDurationMinutes = totalMinutes,
            TotalValue = totalServicesValue + totalProductsValue,
            PaymentMethod = req.PaymentMethod,
            BookingSource = req.BookingSource,
            CreatedAt = DateTime.UtcNow//,
        };
            // 🔹 Servicios
            foreach (var s in selectedServices)
            {
                var proShare = Math.Round(s.Price * commissionRate, 2, MidpointRounding.AwayFromZero);
                var localShare = s.Price - proShare;

                entry.Services.Add(new ReportEntryServiceCatalog
                {
                    ServiceCatalogId = s.Id,
                    ServiceNameSnapshot = s.Name,
                    DurationMinutesSnapshot = s.DurationMinutes,
                    PriceSnapshot = s.Price,
                    CommissionRateSnapshot = commissionRate,
                    ProfessionalShareSnapshot = proShare,
                    LocalShareSnapshot = localShare
                });
            }
        /* Services = selectedServices.Select(s =>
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
         }).ToList(),*/

        // NUEVO: Producto
        /*Products = selectedProducts.Select(p =>
            {
                return new ReportEntryProductCatalog
                {
                    ProductId = p.product.Id,
                    ProductNameSnapshot = p.product.Name,
                    PriceSnapshot = p.product.Price,
                    Quantity = p.quantity,
                    TotalValue = p.product.Price * p.quantity
                };
            }).ToList()
        };*/
        foreach (var p in selectedProducts)
        {
            entry.Products.Add(new ReportEntryProductCatalog
            {
                ProductId = p.product.Id,
                ProductNameSnapshot = p.product.Name,
                PriceSnapshot = p.product.Price,
                Quantity = p.quantity,
                TotalValue = p.product.Price * p.quantity
            });
        }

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