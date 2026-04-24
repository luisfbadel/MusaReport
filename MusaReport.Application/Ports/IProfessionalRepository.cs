using MusaReport.Domain.Entities;
using MusaReport.Domain.Enums;

namespace MusaReport.Application.Ports;

public interface IProfessionalRepository
{
    Task<IReadOnlyList<Professional>> GetAllAsync(CancellationToken ct = default);
    Task<Professional?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task AddAsync(Professional professional, CancellationToken ct = default);
    Task UpdateAsync(Professional professional, CancellationToken ct = default);
    Task DeleteAsync(Guid id, CancellationToken ct = default);
    Task<bool> ExistsByDocumentAsync(DocumentType documentType, string documentNumber, CancellationToken ct = default);
    Task<bool> ExistsByEmailAsync(string email, CancellationToken ct = default);
    Task<bool> ExistsByPhoneAsync(string phone, CancellationToken ct = default);
    Task<bool> ExistsByDocumentOtherAsync(Guid id, DocumentType documentType, string documentNumber, CancellationToken ct = default);
    Task<bool> ExistsByEmailOtherAsync(Guid id, string email, CancellationToken ct = default);
    Task<bool> ExistsByPhoneOtherAsync(Guid id, string phone, CancellationToken ct = default);
    Task<Professional?> GetByIdAsync(Guid id);
}