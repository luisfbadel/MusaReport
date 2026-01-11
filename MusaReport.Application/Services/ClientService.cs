using MusaReport.Application.Common;
using MusaReport.Application.Exceptions;
using MusaReport.Application.Ports;
using MusaReport.Domain.Entities;
using MusaReport.Domain.Enums;

namespace MusaReport.Application.Services;

public sealed class ClientService
{
    private readonly IClientRepository _repo;

    public ClientService(IClientRepository repo) => _repo = repo;

    public Task<IReadOnlyList<Client>> GetAllAsync(CancellationToken ct = default)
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

        if (await _repo.ExistsByDocumentAsync(documentType, documentNumber, ct))
        {
            throw new DuplicateClientException(
                $"El cliente con {documentType} {documentNumber} ya existe en el sistema.");
        }

        var client = new Client
        {
            FirstName = TextNormalizer.NormalizeName(firstName),
            MiddleName = TextNormalizer.NormalizeOptionalName(middleName),
            LastName1 = TextNormalizer.NormalizeName(lastName1),
            LastName2 = TextNormalizer.NormalizeOptionalName(lastName2),
            DocumentType = documentType,
            DocumentNumber = documentNumber.Trim(),
            Address = string.IsNullOrWhiteSpace(address) ? null : address.Trim()
        };

        await _repo.AddAsync(client, ct);
    }

    public Task DeleteAsync(Guid id, CancellationToken ct = default)
        => _repo.DeleteAsync(id, ct);
}