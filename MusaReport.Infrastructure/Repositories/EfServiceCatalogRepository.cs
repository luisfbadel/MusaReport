using Microsoft.EntityFrameworkCore;
using MusaReport.Application.Ports;
using MusaReport.Domain.Entities;
using MusaReport.Infrastructure.Storage;

namespace MusaReport.Infrastructure.Repositories;

public sealed class EfServiceCatalogRepository : IServiceCatalogRepository
{
    private readonly MusaReportDbContext _db;

    public EfServiceCatalogRepository(MusaReportDbContext db) => _db = db;

    public async Task<IReadOnlyList<ServiceCatalog>> GetAllAsync(CancellationToken ct = default)
        => await _db.ServiceCatalogs
            .AsNoTracking()
            .OrderBy(x => x.Category ?? "")
            .ThenBy(x => x.Name)
            .ToListAsync(ct);

    public async Task<ServiceCatalog?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => await _db.ServiceCatalogs
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, ct);

    public async Task AddAsync(ServiceCatalog service, CancellationToken ct = default)
    {
        _db.ServiceCatalogs.Add(service);
        await _db.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(ServiceCatalog service, CancellationToken ct = default)
    {
        var entity = await _db.ServiceCatalogs.FirstOrDefaultAsync(x => x.Id == service.Id, ct);
        if (entity is null)
            throw new ArgumentException("No se encontró el servicio a editar.");

        entity.Name = service.Name;
        entity.Description = service.Description;
        entity.DurationMinutes = service.DurationMinutes;
        entity.Price = service.Price;
        entity.Category = service.Category;
        entity.IsActive = service.IsActive;

        await _db.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var entity = await _db.ServiceCatalogs.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (entity is null) return;

        _db.ServiceCatalogs.Remove(entity);
        await _db.SaveChangesAsync(ct);
    }

    public Task<bool> ExistsByNameAsync(string name, CancellationToken ct = default)
        => _db.ServiceCatalogs.AnyAsync(x => x.Name.ToLower() == name.ToLower(), ct);
}