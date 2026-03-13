using Microsoft.EntityFrameworkCore;
using MusaReport.Application.Ports;
using MusaReport.Domain.Entities;
using MusaReport.Infrastructure.Storage;

namespace MusaReport.Infrastructure.Repositories;

public sealed class EfProfessionalCommissionPolicyRepository : IProfessionalCommissionPolicyRepository
{
    private readonly MusaReportDbContext _db;

    public EfProfessionalCommissionPolicyRepository(MusaReportDbContext db)
        => _db = db;

    public async Task<ProfessionalCommissionPolicy?> GetApplicableAsync(
        Guid professionalId,
        DateOnly date,
        CancellationToken ct = default)
    {
        return await _db.ProfessionalCommissionPolicies
            .AsNoTracking()
            .Where(x =>
                x.ProfessionalId == professionalId &&
                x.ValidFrom <= date &&
                (x.ValidTo == null || x.ValidTo >= date))
            .OrderByDescending(x => x.ValidFrom)
            .FirstOrDefaultAsync(ct);
    }

    public async Task<IReadOnlyList<ProfessionalCommissionPolicy>>
        GetByProfessionalAsync(Guid professionalId, CancellationToken ct = default)
    {
        return await _db.ProfessionalCommissionPolicies
            .AsNoTracking()
            .Where(x => x.ProfessionalId == professionalId)
            .OrderByDescending(x => x.ValidFrom)
            .ToListAsync(ct);
    }

    public async Task AddAsync(
        ProfessionalCommissionPolicy policy,
        CancellationToken ct = default)
    {
        _db.ProfessionalCommissionPolicies.Add(policy);
        await _db.SaveChangesAsync(ct);
    }

    public async Task CloseOpenPolicyAsync(
        Guid professionalId,
        DateOnly validTo,
        CancellationToken ct = default)
    {
        var open = await _db.ProfessionalCommissionPolicies
            .Where(x =>
                x.ProfessionalId == professionalId &&
                x.ValidTo == null)
            .ToListAsync(ct);

        foreach (var item in open)
            item.ValidTo = validTo;

        if (open.Count > 0)
            await _db.SaveChangesAsync(ct);
    }

    public Task<bool> HasOverlapAsync(
        Guid professionalId,
        DateOnly from,
        DateOnly? to,
        CancellationToken ct = default)
    {
        return _db.ProfessionalCommissionPolicies.AnyAsync(x =>
            x.ProfessionalId == professionalId &&
            (to == null || x.ValidFrom <= to) &&
            (x.ValidTo == null || x.ValidTo >= from),
            ct);
    }
}