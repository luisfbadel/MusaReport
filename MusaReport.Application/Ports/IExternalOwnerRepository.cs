using MusaReport.Domain.Entities;

namespace MusaReport.Application.Ports;

public interface IExternalOwnerRepository
{
    Task<ExternalOwner?> GetByIdAsync(Guid id, CancellationToken ct = default);

    Task<IReadOnlyList<ExternalOwner>> GetAllActiveAsync(CancellationToken ct = default);

    Task AddAsync(ExternalOwner owner, CancellationToken ct = default);

    Task UpdateAsync(ExternalOwner owner, CancellationToken ct = default);

    Task DeleteAsync(Guid id, CancellationToken ct = default);
}