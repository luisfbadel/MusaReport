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

    public async Task<Professional?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => await _db.Professionals
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, ct);

    public async Task AddAsync(Professional professional, CancellationToken ct = default)
    {
        _db.Professionals.Add(professional);
        await _db.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(Professional professional, CancellationToken ct = default)
    {
        var entity = await _db.Professionals.FirstOrDefaultAsync(x => x.Id == professional.Id, ct);
        if (entity is null)
            throw new ArgumentException("No se encontró el profesional a editar.");

        entity.FirstName = professional.FirstName;
        entity.MiddleName = professional.MiddleName;
        entity.LastName1 = professional.LastName1;
        entity.LastName2 = professional.LastName2;
        entity.DocumentType = professional.DocumentType;
        entity.DocumentNumber = professional.DocumentNumber;
        entity.Email = professional.Email;
        entity.Phone = professional.Phone;
        entity.Address = professional.Address;
        entity.IsActive = professional.IsActive;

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

    public Task<bool> ExistsByDocumentOtherAsync(Guid id, DocumentType documentType, string documentNumber, CancellationToken ct = default)
        => _db.Professionals.AnyAsync(x =>
            x.Id != id &&
            x.DocumentType == documentType &&
            x.DocumentNumber.ToLower() == documentNumber.ToLower(), ct);

    public Task<bool> ExistsByEmailOtherAsync(Guid id, string email, CancellationToken ct = default)
        => _db.Professionals.AnyAsync(x => x.Id != id && x.Email.ToLower() == email.ToLower(), ct);

    public Task<bool> ExistsByPhoneOtherAsync(Guid id, string phone, CancellationToken ct = default)
        => _db.Professionals.AnyAsync(x => x.Id != id && x.Phone == phone, ct);

    public async Task<Professional?> GetByIdAsync(Guid id)
    {
        return await _db.Professionals
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id);
    }
}