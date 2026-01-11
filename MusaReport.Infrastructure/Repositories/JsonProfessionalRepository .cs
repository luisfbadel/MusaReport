using MusaReport.Application.Ports;
using MusaReport.Domain.Entities;
using MusaReport.Domain.Enums;
using MusaReport.Infrastructure.Storage;

namespace MusaReport.Infrastructure.Repositories;

public sealed class JsonProfessionalRepository : IProfessionalRepository
{
    private const string FileName = "professionals.json";
    private readonly JsonFileStore _store;

    public JsonProfessionalRepository(JsonFileStore store) => _store = store;

    public async Task<IReadOnlyList<Professional>> GetAllAsync(CancellationToken ct = default)
        => await _store.ReadListAsync<Professional>(FileName, ct);

    public async Task AddAsync(Professional professional, CancellationToken ct = default)
    {
        var all = await _store.ReadListAsync<Professional>(FileName, ct);
        all.Add(professional);
        await _store.WriteListAsync(FileName, all, ct);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var all = await _store.ReadListAsync<Professional>(FileName, ct);
        all.RemoveAll(p => p.Id == id);
        await _store.WriteListAsync(FileName, all, ct);
    }

    public async Task<bool> ExistsByDocumentAsync(DocumentType documentType, string documentNumber, CancellationToken ct = default)
    {
        var all = await _store.ReadListAsync<Professional>(FileName, ct);
        return all.Any(p =>
            p.DocumentType == documentType &&
            p.DocumentNumber.Equals(documentNumber, StringComparison.OrdinalIgnoreCase));
    }
}