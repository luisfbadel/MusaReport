using Microsoft.EntityFrameworkCore;
using MusaReport.Application.Ports;
using MusaReport.Domain.Entities;
using MusaReport.Infrastructure.Storage;

namespace MusaReport.Infrastructure.Repositories;

public sealed class EfProductCatalogRepository : IProductCatalogRepository
{
    private readonly MusaReportDbContext _db;

    public EfProductCatalogRepository(MusaReportDbContext db)
    {
        _db = db;
    }

    public async Task<ProductCatalog?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        return await _db.ProductCatalogs
            .FirstOrDefaultAsync(x => x.Id == id, ct);
    }

    public async Task<IReadOnlyList<ProductCatalog>> GetAllActiveAsync(CancellationToken ct = default)
    {
        return await _db.ProductCatalogs
            .AsNoTracking()
            .Where(x => x.IsActive)
            .OrderBy(x => x.Name)
            .ToListAsync(ct);
    }

    public async Task AddAsync(ProductCatalog product, CancellationToken ct = default)
    {
        _db.ProductCatalogs.Add(product);
        await _db.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(ProductCatalog product, CancellationToken ct = default)
    {
        var existing = await _db.ProductCatalogs
            .FirstOrDefaultAsync(x => x.Id == product.Id, ct);

        if (existing is null)
            return;

        existing.Name = product.Name;
        existing.Description = product.Description;
        existing.Price = product.Price;
        existing.IsActive = product.IsActive;

        await _db.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var entity = await _db.ProductCatalogs.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (entity is null) return;

        entity.IsActive = false; // soft delete (igual que servicios)
        await _db.SaveChangesAsync(ct);
    }
}