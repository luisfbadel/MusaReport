using MusaReport.Application.Common;
using MusaReport.Application.Ports;
using MusaReport.Domain.Entities;

namespace MusaReport.Application.Services;

public sealed class ServiceCatalogService
{
    private readonly IServiceCatalogRepository _repo;

    public ServiceCatalogService(IServiceCatalogRepository repo) => _repo = repo;

    public Task<IReadOnlyList<ServiceCatalog>> GetAllAsync(CancellationToken ct = default)
        => _repo.GetAllAsync(ct);

    public async Task AddAsync(
        string name,
        string? description,
        int durationMinutes,
        decimal price,
        string? category,
        CancellationToken ct = default)
    {
        ValidateCommon(name, durationMinutes, price);

        var item = new ServiceCatalog
        {
            Name = TextNormalizer.NormalizeName(name),
            Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim(),
            DurationMinutes = durationMinutes,
            Price = price,
            Category = string.IsNullOrWhiteSpace(category) ? null : TextNormalizer.NormalizeName(category),
            IsActive = true
        };

        await _repo.AddAsync(item, ct);
    }

    public async Task UpdateAsync(
        Guid id,
        string name,
        string? description,
        int durationMinutes,
        decimal price,
        string? category,
        CancellationToken ct = default)
    {
        ValidateCommon(name, durationMinutes, price);

        var item = new ServiceCatalog
        {
            Id = id,
            Name = TextNormalizer.NormalizeName(name),
            Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim(),
            DurationMinutes = durationMinutes,
            Price = price,
            Category = string.IsNullOrWhiteSpace(category) ? null : TextNormalizer.NormalizeName(category),
            IsActive = true
        };

        await _repo.UpdateAsync(item, ct);
    }

    public Task DeleteAsync(Guid id, CancellationToken ct = default)
        => _repo.DeleteAsync(id, ct);

    private static void ValidateCommon(string name, int durationMinutes, decimal price)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Nombre del servicio es obligatorio.", nameof(name));

        if (durationMinutes <= 0)
            throw new ArgumentException("La duración debe ser mayor que 0 minutos.", nameof(durationMinutes));

        if (price < 0)
            throw new ArgumentException("El precio no puede ser negativo.", nameof(price));
    }
}