using MusaReport.Application.Ports;
using MusaReport.Domain.Entities;

namespace MusaReport.Application.Services;

public sealed class ProfessionalCommissionService
{
    private readonly IProfessionalCommissionPolicyRepository _repo;

    public ProfessionalCommissionService(IProfessionalCommissionPolicyRepository repo) => _repo = repo;

    public async Task SetCommissionAsync(Guid professionalId, decimal percent, DateOnly validFrom, CancellationToken ct = default)
    {
        if (professionalId == Guid.Empty) throw new ArgumentException("Profesional inválido.");
        if (percent <= 0 || percent >= 100) throw new ArgumentException("El porcentaje debe estar entre 0 y 100.");

        var rate = percent / 100m;

        await _repo.CloseOpenPolicyAsync(professionalId, validFrom.AddDays(-1), ct);

        if (await _repo.HasOverlapAsync(professionalId, validFrom, null, ct))
            throw new ArgumentException("Ya existe una comisión configurada que se cruza con ese rango.");

        var policy = new ProfessionalCommissionPolicy
        {
            ProfessionalId = professionalId,
            CommissionRate = rate,
            ValidFrom = validFrom,
            ValidTo = null
        };

        await _repo.AddAsync(policy, ct);
    }

    public async Task<decimal> GetRateForDateAsync(Guid professionalId, DateOnly date, CancellationToken ct = default)
    {
        if (professionalId == Guid.Empty) return 0m;

        var policy = await _repo.GetApplicableAsync(professionalId, date, ct);
        return policy?.CommissionRate ?? 0m;
    }

    public async Task<decimal> GetPercentForDateAsync(Guid professionalId, DateOnly date, CancellationToken ct = default)
    {
        var rate = await GetRateForDateAsync(professionalId, date, ct);
        return Math.Round(rate * 100m, 2);
    }

    public Task SetRateAsync(Guid professionalId, decimal rate, DateOnly validFrom, CancellationToken ct = default)
        => SetCommissionAsync(professionalId, percent: rate, validFrom: validFrom, ct: ct);

    public Task<decimal> GetRateAsync(Guid professionalId, DateOnly date, CancellationToken ct = default)
        => GetRateForDateAsync(professionalId, date, ct);
}