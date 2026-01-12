using MusaReport.Domain.Entities;

namespace MusaReport.Application.Ports;

public interface IServiceCatalogRepository
{
    Task<IReadOnlyList<ServiceCatalog>> GetAllAsync(CancellationToken ct = default);
    Task<ServiceCatalog?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task AddAsync(ServiceCatalog service, CancellationToken ct = default);
    Task UpdateAsync(ServiceCatalog service, CancellationToken ct = default);
    Task DeleteAsync(Guid id, CancellationToken ct = default);
}