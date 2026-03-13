using MusaReport.Application.Common;
using MusaReport.Application.Ports;
using MusaReport.Domain.Entities;
using MusaReport.Domain.Enums;

namespace MusaReport.Application.Services;

public sealed class ProfessionalService
{
    private readonly IProfessionalRepository _repo;
    private readonly ProfessionalCommissionService _commissions;

    public ProfessionalService(
        IProfessionalRepository repo,
        ProfessionalCommissionService commissions)
    {
        _repo = repo;
        _commissions = commissions;
    }

    public Task<IReadOnlyList<Professional>> GetAllAsync(CancellationToken ct = default)
        => _repo.GetAllAsync(ct);

    public async Task AddAsync(
        string firstName,
        string? middleName,
        string lastName1,
        string? lastName2,
        DocumentType documentType,
        string documentNumber,
        string email,
        string phone,
        string? address,
        decimal commissionPercent,
        CancellationToken ct = default)
    {
        ValidateCommon(firstName, lastName1, documentNumber, email, phone);
        ValidateCommission(commissionPercent);

        var normalizedDoc = documentNumber.Trim();
        var normalizedEmail = email.Trim().ToLowerInvariant();
        var normalizedPhone = NormalizePhone(phone);

        if (!EmailValidator.IsValid(normalizedEmail))
            throw new ArgumentException("Email inválido.", nameof(email));

        if (await _repo.ExistsByDocumentAsync(documentType, normalizedDoc, ct))
            throw new ArgumentException($"El profesional con {documentType} {normalizedDoc} ya existe en el sistema.");

        if (await _repo.ExistsByEmailAsync(normalizedEmail, ct))
            throw new ArgumentException("Ya existe un profesional con ese email en el sistema.");

        if (await _repo.ExistsByPhoneAsync(normalizedPhone, ct))
            throw new ArgumentException("Ya existe un profesional con ese celular en el sistema.");

        var professional = new Professional
        {
            FirstName = TextNormalizer.NormalizeName(firstName),
            MiddleName = TextNormalizer.NormalizeOptionalName(middleName),
            LastName1 = TextNormalizer.NormalizeName(lastName1),
            LastName2 = TextNormalizer.NormalizeOptionalName(lastName2),
            DocumentType = documentType,
            DocumentNumber = normalizedDoc,
            Email = normalizedEmail,
            Phone = normalizedPhone,
            Address = string.IsNullOrWhiteSpace(address) ? null : address.Trim(),
            IsActive = true
        };

        await _repo.AddAsync(professional, ct);

        var today = DateOnly.FromDateTime(DateTime.Today);
        await _commissions.SetCommissionAsync(
            professionalId: professional.Id,
            percent: commissionPercent,
            validFrom: today,
            ct: ct);
    }

    public async Task UpdateAsync(
        Guid id,
        string firstName,
        string? middleName,
        string lastName1,
        string? lastName2,
        DocumentType documentType,
        string documentNumber,
        string email,
        string phone,
        string? address,
        decimal commissionPercent,
        CancellationToken ct = default)
    {
        if (id == Guid.Empty)
            throw new ArgumentException("Profesional inválido.", nameof(id));

        ValidateCommon(firstName, lastName1, documentNumber, email, phone);
        ValidateCommission(commissionPercent);

        var normalizedDoc = documentNumber.Trim();
        var normalizedEmail = email.Trim().ToLowerInvariant();
        var normalizedPhone = NormalizePhone(phone);

        if (!EmailValidator.IsValid(normalizedEmail))
            throw new ArgumentException("Email inválido.", nameof(email));

        if (await _repo.ExistsByDocumentOtherAsync(id, documentType, normalizedDoc, ct))
            throw new ArgumentException($"Ya existe otro profesional con {documentType} {normalizedDoc}.");

        if (await _repo.ExistsByEmailOtherAsync(id, normalizedEmail, ct))
            throw new ArgumentException("Ya existe otro profesional con ese email.");

        if (await _repo.ExistsByPhoneOtherAsync(id, normalizedPhone, ct))
            throw new ArgumentException("Ya existe otro profesional con ese celular.");

        var updated = new Professional
        {
            Id = id,
            FirstName = TextNormalizer.NormalizeName(firstName),
            MiddleName = TextNormalizer.NormalizeOptionalName(middleName),
            LastName1 = TextNormalizer.NormalizeName(lastName1),
            LastName2 = TextNormalizer.NormalizeOptionalName(lastName2),
            DocumentType = documentType,
            DocumentNumber = normalizedDoc,
            Email = normalizedEmail,
            Phone = normalizedPhone,
            Address = string.IsNullOrWhiteSpace(address) ? null : address.Trim(),
            IsActive = true
        };

        await _repo.UpdateAsync(updated, ct);

        var today = DateOnly.FromDateTime(DateTime.Today);

        var currentRate = await _commissions.GetRateForDateAsync(id, today, ct);
        var currentPercent = Math.Round(currentRate * 100m, 2);

        if (currentPercent != commissionPercent)
        {
            await _commissions.SetCommissionAsync(
                professionalId: id,
                percent: commissionPercent,
                validFrom: today,
                ct: ct);
        }
    }

    public async Task<decimal> GetCommissionPercentForDateAsync(Guid professionalId, DateOnly date, CancellationToken ct = default)
    {
        var rate = await _commissions.GetRateForDateAsync(professionalId, date, ct);
        return Math.Round(rate * 100m, 2);
    }

    public Task DeleteAsync(Guid id, CancellationToken ct = default)
        => _repo.DeleteAsync(id, ct);

    private static void ValidateCommon(string firstName, string lastName1, string documentNumber, string email, string phone)
    {
        if (string.IsNullOrWhiteSpace(firstName))
            throw new ArgumentException("Primer nombre es obligatorio.", nameof(firstName));

        if (string.IsNullOrWhiteSpace(lastName1))
            throw new ArgumentException("Primer apellido es obligatorio.", nameof(lastName1));

        if (string.IsNullOrWhiteSpace(documentNumber))
            throw new ArgumentException("Número de documento es obligatorio.", nameof(documentNumber));

        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("Email es obligatorio.", nameof(email));

        if (string.IsNullOrWhiteSpace(phone))
            throw new ArgumentException("Celular es obligatorio.", nameof(phone));
    }

    private static void ValidateCommission(decimal percent)
    {
        if (percent <= 0 || percent >= 100)
            throw new ArgumentException("El % de comisión debe estar entre 0 y 100.");
    }

    private static string NormalizePhone(string phone)
        => new string((phone ?? "").Where(char.IsDigit).ToArray());
}