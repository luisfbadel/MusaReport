using MusaReport.Application.Ports;
using MusaReport.Domain.Entities;
using MusaReport.Infrastructure.Storage;

namespace MusaReport.Infrastructure.Repositories;

public sealed class JsonServiceRepository : IServiceRepository
{
    private const string FileName = "services.json";
    private readonly JsonFileStore _store;

    public JsonServiceRepository(JsonFileStore store) => _store = store;

    public async Task<IReadOnlyList<Service>> GetAllAsync(CancellationToken ct = default)
        => await _store.ReadListAsync<Service>(FileName, ct);

    public async Task AddAsync(Service service, CancellationToken ct = default)
    {
        var all = await _store.ReadListAsync<Service>(FileName, ct);
        all.Add(service);
        await _store.WriteListAsync(FileName, all, ct);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var all = await _store.ReadListAsync<Service>(FileName, ct);
        all.RemoveAll(s => s.Id == id);
        await _store.WriteListAsync(FileName, all, ct);
    }

    public async Task<bool> ExistsByNameAsync(string name, CancellationToken ct = default)
    {
        var all = await _store.ReadListAsync<Service>(FileName, ct);
        return all.Any(s => s.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
    }
}