using Microsoft.EntityFrameworkCore;
using MusaReport.Application.Ports;
using MusaReport.Domain.Entities;
using MusaReport.Domain.Enums;
using MusaReport.Infrastructure.Storage;

namespace MusaReport.Infrastructure.Repositories;

public sealed class EfProfessionalRepository : IProfessionalRepository
{
    private readonly MusaReportDbContext _db;

    public EfProfessionalRepository(MusaReportDbContext db) => _db = db;

    public async Task<IReadOnlyList<Professional>> GetAllAsync(CancellationToken ct = default)
        => await _db.Professionals
            .AsNoTracking()
            .OrderBy(x => x.FirstName)
            .ThenBy(x => x.MiddleName)
            .ThenBy(x => x.LastName1)
            .ThenBy(x => x.LastName2)
            .ToListAsync(ct);

    public async Task AddAsync(Professional professional, CancellationToken ct = default)
    {
        _db.Professionals.Add(professional);
        await _db.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var entity = await _db.Professionals.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (entity is null) return;

        _db.Professionals.Remove(entity);
        await _db.SaveChangesAsync(ct);
    }

    public Task<bool> ExistsByDocumentAsync(DocumentType documentType, string documentNumber, CancellationToken ct = default)
        => _db.Professionals.AnyAsync(x =>
            x.DocumentType == documentType &&
            x.DocumentNumber.ToLower() == documentNumber.ToLower(), ct);

    public Task<bool> ExistsByEmailAsync(string email, CancellationToken ct = default)
        => _db.Professionals.AnyAsync(x => x.Email.ToLower() == email.ToLower(), ct);

    public Task<bool> ExistsByPhoneAsync(string phone, CancellationToken ct = default)
        => _db.Professionals.AnyAsync(x => x.Phone == phone, ct);
}