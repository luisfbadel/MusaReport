using MusaReport.Domain.Entities;

namespace MusaReport.Application.Ports;

public interface IServiceCatalogRepository
{
    Task<IReadOnlyList<ServiceCatalog>> GetAllAsync(CancellationToken ct = default);
    Task AddAsync(ServiceCatalog service, CancellationToken ct = default);
    Task UpdateAsync(ServiceCatalog service, CancellationToken ct = default);
    Task DeleteAsync(Guid id, CancellationToken ct = default);
    Task<bool> ExistsByNameAsync(string name, CancellationToken ct = default);
}