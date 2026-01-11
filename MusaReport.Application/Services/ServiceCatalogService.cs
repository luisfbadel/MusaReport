using MusaReport.Application.Common;
using MusaReport.Application.Ports;
using MusaReport.Domain.Entities;

namespace MusaReport.Application.Services;

public sealed class ServiceCatalogService
{
    private readonly IServiceRepository _repo;

    public ServiceCatalogService(IServiceRepository repo) => _repo = repo;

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
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Nombre del servicio es obligatorio.", nameof(name));

        if (durationMinutes <= 0)
            throw new ArgumentException("La duración debe ser mayor que 0 minutos.", nameof(durationMinutes));

        if (price < 0)
            throw new ArgumentException("El precio no puede ser negativo.", nameof(price));

        var normalizedName = TextNormalizer.NormalizeName(name);

        if (await _repo.ExistsByNameAsync(normalizedName, ct))
            throw new ArgumentException($"El servicio \"{normalizedName}\" ya existe.");

        var item = new ServiceCatalog
        {
            Name = normalizedName,
            Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim(),
            DurationMinutes = durationMinutes,
            Price = price,
            Category = string.IsNullOrWhiteSpace(category) ? null : TextNormalizer.NormalizeName(category),
            IsActive = true
        };

        await _repo.AddAsync(item, ct);
    }

    public Task DeleteAsync(Guid id, CancellationToken ct = default)
        => _repo.DeleteAsync(id, ct);
}