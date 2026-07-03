using Microsoft.EntityFrameworkCore;
using MusaReport.Application.Ports;
using MusaReport.Domain.Entities;
using MusaReport.Infrastructure.Storage;

namespace MusaReport.Infrastructure.Repositories;

public sealed class EfExternalOwnerRepository : IExternalOwnerRepository
{
    private readonly MusaReportDbContext _db;

    public EfExternalOwnerRepository(MusaReportDbContext db)
    {
        _db = db;
    }

    public async Task<ExternalOwner?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => await _db.ExternalOwners
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, ct);

    public async Task<IReadOnlyList<ExternalOwner>> GetAllActiveAsync(CancellationToken ct = default)
        => await _db.ExternalOwners
            .AsNoTracking()
            .Where(x => x.IsActive)
            .OrderBy(x => x.Name)
            .ToListAsync(ct);

    public async Task AddAsync(ExternalOwner owner, CancellationToken ct = default)
    {
        _db.ExternalOwners.Add(owner);
        await _db.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(ExternalOwner owner, CancellationToken ct = default)
    {
        var existing = await _db.ExternalOwners.FirstOrDefaultAsync(x => x.Id == owner.Id, ct);

        if (existing is null)
            throw new Exception("Proveedor no encontrado.");

        existing.Name = owner.Name;
        existing.Phone = owner.Phone;
        existing.Email = owner.Email;
        existing.CommissionRate = owner.CommissionRate;
        existing.IsActive = owner.IsActive;

        await _db.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var existing = await _db.ExternalOwners.FirstOrDefaultAsync(x => x.Id == id, ct);

        if (existing is null)
            return;

        existing.IsActive = false;

        await _db.SaveChangesAsync(ct);
    }
}