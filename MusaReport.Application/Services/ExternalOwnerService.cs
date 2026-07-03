using MusaReport.Application.Ports;
using MusaReport.Domain.Entities;

namespace MusaReport.Application.Services;

public sealed class ExternalOwnerService
{
    private readonly IExternalOwnerRepository _repo;

    public ExternalOwnerService(IExternalOwnerRepository repo)
    {
        _repo = repo;
    }

    public Task<IReadOnlyList<ExternalOwner>> GetAllAsync(CancellationToken ct = default)
        => _repo.GetAllActiveAsync(ct);

    public Task<ExternalOwner?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => _repo.GetByIdAsync(id, ct);

    public async Task AddAsync(
        string name,
        string? phone,
        string? email,
        decimal commissionRate,
        CancellationToken ct = default)
    {
        Validate(name, commissionRate);

        var owner = new ExternalOwner
        {
            Name = Normalize(name),
            Phone = NormalizeNullable(phone),
            Email = NormalizeNullable(email),
            CommissionRate = commissionRate,
            IsActive = true
        };

        await _repo.AddAsync(owner, ct);
    }

    public async Task UpdateAsync(
        Guid id,
        string name,
        string? phone,
        string? email,
        decimal commissionRate,
        CancellationToken ct = default)
    {
        if (id == Guid.Empty)
            throw new ArgumentException("Proveedor inválido.", nameof(id));

        Validate(name, commissionRate);

        var owner = new ExternalOwner
        {
            Id = id,
            Name = Normalize(name),
            Phone = NormalizeNullable(phone),
            Email = NormalizeNullable(email),
            CommissionRate = commissionRate,
            IsActive = true
        };

        await _repo.UpdateAsync(owner, ct);
    }

    public Task DeleteAsync(Guid id, CancellationToken ct = default)
        => _repo.DeleteAsync(id, ct);

    private static void Validate(string name, decimal commissionRate)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("El nombre del proveedor es obligatorio.", nameof(name));

        if (commissionRate <= 0 || commissionRate > 100)
            throw new ArgumentException("La comisión debe estar entre 1 y 100.", nameof(commissionRate));
    }

    private static string Normalize(string value)
        => value.Trim();

    private static string? NormalizeNullable(string? value)
        => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}