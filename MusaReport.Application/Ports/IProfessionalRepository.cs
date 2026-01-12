using MusaReport.Domain.Entities;
using MusaReport.Domain.Enums;

namespace MusaReport.Application.Ports;

public interface IProfessionalRepository
{
    Task<IReadOnlyList<Professional>> GetAllAsync(CancellationToken ct = default);
    Task AddAsync(Professional professional, CancellationToken ct = default);
    Task DeleteAsync(Guid id, CancellationToken ct = default);
    Task<bool> ExistsByDocumentAsync(DocumentType documentType, string documentNumber, CancellationToken ct = default);
    Task<bool> ExistsByEmailAsync(string email, CancellationToken ct = default);
    Task<bool> ExistsByPhoneAsync(string phone, CancellationToken ct = default);
}