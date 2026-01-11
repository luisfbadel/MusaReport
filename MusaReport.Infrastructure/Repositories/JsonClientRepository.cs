using MusaReport.Application.Ports;
using MusaReport.Domain.Entities;
using MusaReport.Domain.Enums;
using MusaReport.Infrastructure.Storage;

namespace MusaReport.Infrastructure.Repositories;

public sealed class JsonClientRepository : IClientRepository
{
    private const string FileName = "clients.json";
    private readonly JsonFileStore _store;

    public JsonClientRepository(JsonFileStore store) => _store = store;

    public async Task<IReadOnlyList<Client>> GetAllAsync(CancellationToken ct = default)
        => await _store.ReadListAsync<Client>(FileName, ct);

    public async Task AddAsync(Client client, CancellationToken ct = default)
    {
        var all = await _store.ReadListAsync<Client>(FileName, ct);
        all.Add(client);
        await _store.WriteListAsync(FileName, all, ct);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var all = await _store.ReadListAsync<Client>(FileName, ct);
        all.RemoveAll(x => x.Id == id);
        await _store.WriteListAsync(FileName, all, ct);
    }

    public async Task<bool> ExistsByDocumentAsync(
    DocumentType documentType,
    string documentNumber,
    CancellationToken ct = default)
    {
        var all = await _store.ReadListAsync<Client>(FileName, ct);

        return all.Any(c =>
            c.DocumentType == documentType &&
            c.DocumentNumber.Equals(documentNumber, StringComparison.OrdinalIgnoreCase));
    }
}
