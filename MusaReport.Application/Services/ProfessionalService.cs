using MusaReport.Application.Common;
using MusaReport.Application.Ports;
using MusaReport.Domain.Entities;
using MusaReport.Domain.Enums;

namespace MusaReport.Application.Services;

public sealed class ProfessionalService
{
    private readonly IProfessionalRepository _repo;

    public ProfessionalService(IProfessionalRepository repo) => _repo = repo;

    public Task<IReadOnlyList<Professional>> GetAllAsync(CancellationToken ct = default)
        => _repo.GetAllAsync(ct);

    public async Task AddAsync(
        string firstName,
        string? middleName,
        string lastName1,
        string? lastName2,
        DocumentType documentType,
        string documentNumber,
        string? address,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(firstName))
            throw new ArgumentException("Primer nombre es obligatorio.", nameof(firstName));

        if (string.IsNullOrWhiteSpace(lastName1))
            throw new ArgumentException("Primer apellido es obligatorio.", nameof(lastName1));

        if (string.IsNullOrWhiteSpace(documentNumber))
            throw new ArgumentException("Número de documento es obligatorio.", nameof(documentNumber));

        var normalizedDoc = documentNumber.Trim();

        if (await _repo.ExistsByDocumentAsync(documentType, normalizedDoc, ct))
            throw new ArgumentException($"El profesional con {documentType} {normalizedDoc} ya existe en el sistema.");

        var professional = new Professional
        {
            FirstName = TextNormalizer.NormalizeName(firstName),
            MiddleName = TextNormalizer.NormalizeOptionalName(middleName),
            LastName1 = TextNormalizer.NormalizeName(lastName1),
            LastName2 = TextNormalizer.NormalizeOptionalName(lastName2),
            DocumentType = documentType,
            DocumentNumber = normalizedDoc,
            Address = string.IsNullOrWhiteSpace(address) ? null : address.Trim(),
            IsActive = true
        };

        await _repo.AddAsync(professional, ct);
    }

    public Task DeleteAsync(Guid id, CancellationToken ct = default)
        => _repo.DeleteAsync(id, ct);
}