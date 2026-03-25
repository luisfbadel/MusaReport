using MusaReport.Domain.Entities;

namespace MusaReport.Application.Ports;

public interface IProductCatalogRepository
{
    Task<ProductCatalog?> GetByIdAsync(Guid id, CancellationToken ct = default);

    Task<IReadOnlyList<ProductCatalog>> GetAllActiveAsync(CancellationToken ct = default);

    Task AddAsync(ProductCatalog product, CancellationToken ct = default);

    Task UpdateAsync(ProductCatalog product, CancellationToken ct = default);

    Task DeleteAsync(Guid id, CancellationToken ct = default);
}
