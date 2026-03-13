using MusaReport.Domain.Entities;

namespace MusaReport.Application.Ports;

public interface IProfessionalCommissionPolicyRepository
{
    Task<ProfessionalCommissionPolicy?> GetApplicableAsync(Guid professionalId, DateOnly date, CancellationToken ct = default);
    Task<IReadOnlyList<ProfessionalCommissionPolicy>> GetByProfessionalAsync(Guid professionalId, CancellationToken ct = default);
    Task AddAsync(ProfessionalCommissionPolicy policy, CancellationToken ct = default);
    Task CloseOpenPolicyAsync(Guid professionalId, DateOnly validTo, CancellationToken ct = default);
    Task<bool> HasOverlapAsync(Guid professionalId, DateOnly from, DateOnly? to, CancellationToken ct = default);
}