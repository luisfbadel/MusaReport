using Microsoft.EntityFrameworkCore;
using MusaReport.Application.Ports;
using MusaReport.Domain.Entities;
using MusaReport.Domain.Enums;
using MusaReport.Infrastructure.Storage;

namespace MusaReport.Infrastructure.Repositories;

public sealed class EfClientRepository : IClientRepository
{
    private readonly MusaReportDbContext _db;

    public EfClientRepository(MusaReportDbContext db) => _db = db;

    public async Task<IReadOnlyList<Client>> GetAllAsync(CancellationToken ct = default)
        => await _db.Clients
            .AsNoTracking()
            .OrderBy(x => x.FirstName)
            .ThenBy(x => x.MiddleName)
            .ThenBy(x => x.LastName1)
            .ThenBy(x => x.LastName2)
            .ToListAsync(ct);

    public async Task<Client?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => await _db.Clients
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, ct);

    public async Task AddAsync(Client client, CancellationToken ct = default)
    {
        _db.Clients.Add(client);
        await _db.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(Client client, CancellationToken ct = default)
    {
        var entity = await _db.Clients.FirstOrDefaultAsync(x => x.Id == client.Id, ct);
        if (entity is null)
            throw new ArgumentException("No se encontró el cliente a editar.");

        entity.FirstName = client.FirstName;
        entity.MiddleName = client.MiddleName;
        entity.LastName1 = client.LastName1;
        entity.LastName2 = client.LastName2;
        entity.DocumentType = client.DocumentType;
        entity.DocumentNumber = client.DocumentNumber;
        entity.Email = client.Email;
        entity.Phone = client.Phone;
        entity.Address = client.Address;

        await _db.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var entity = await _db.Clients.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (entity is null) return;

        _db.Clients.Remove(entity);
        await _db.SaveChangesAsync(ct);
    }

    public Task<bool> ExistsByDocumentAsync(DocumentType documentType, string documentNumber, CancellationToken ct = default)
        => _db.Clients.AnyAsync(x =>
            x.DocumentType == documentType &&
            x.DocumentNumber.ToLower() == documentNumber.ToLower(), ct);

    public Task<bool> ExistsByEmailAsync(string email, CancellationToken ct = default)
        => _db.Clients.AnyAsync(x => x.Email.ToLower() == email.ToLower(), ct);

    public Task<bool> ExistsByPhoneAsync(string phone, CancellationToken ct = default)
        => _db.Clients.AnyAsync(x => x.Phone == phone, ct);

    public Task<bool> ExistsByDocumentOtherAsync(Guid id, DocumentType documentType, string documentNumber, CancellationToken ct = default)
        => _db.Clients.AnyAsync(x =>
            x.Id != id &&
            x.DocumentType == documentType &&
            x.DocumentNumber.ToLower() == documentNumber.ToLower(), ct);

    public Task<bool> ExistsByEmailOtherAsync(Guid id, string email, CancellationToken ct = default)
        => _db.Clients.AnyAsync(x => x.Id != id && x.Email.ToLower() == email.ToLower(), ct);

    public Task<bool> ExistsByPhoneOtherAsync(Guid id, string phone, CancellationToken ct = default)
        => _db.Clients.AnyAsync(x => x.Id != id && x.Phone == phone, ct);
}