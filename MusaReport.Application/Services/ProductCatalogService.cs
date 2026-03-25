using MusaReport.Application.Ports;
using MusaReport.Domain.Entities;
using MusaReport.Domain.Enums;

namespace MusaReport.Application.Services;

public sealed class ProductCatalogService
{
    private readonly IProductCatalogRepository _repo;

    public ProductCatalogService(IProductCatalogRepository repo)
    {
        _repo = repo;
    }

    // ================= GET =================
    public Task<IReadOnlyList<ProductCatalog>> GetAllAsync(CancellationToken ct = default)
        => _repo.GetAllActiveAsync(ct);

    // ================= ADD =================
    public async Task AddAsync(
        string name,
        string? description,
        decimal price, 
        OwnerType ownerType, 
        Guid? ownerId,
        CancellationToken ct = default)
    {
        Validate(name, price);

        if (ownerType == OwnerType.External && ownerId == null)
            throw new ArgumentException("El producto externo debe tener un proveedor.");

        if (ownerType == OwnerType.Local)
            ownerId = null;

        var product = new ProductCatalog
        {
            Name = Normalize(name),
            Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim(),
            Price = price,
            IsActive = true,

            OwnerType = ownerType,
            OwnerId = ownerType == OwnerType.External ? ownerId : null
        };

        await _repo.AddAsync(product, ct);
    }

    // ================= UPDATE =================
    public async Task UpdateAsync(
        Guid id,
        string name,
        string? description,
        decimal price, 
        OwnerType ownerType, 
        Guid? ownerId,
        CancellationToken ct = default)
    {
        if (id == Guid.Empty)
            throw new ArgumentException("Producto inválido.", nameof(id));

        Validate(name, price);
        if (ownerType == OwnerType.External && ownerId == null)
            throw new ArgumentException("El producto externo debe tener un proveedor.");

        if (ownerType == OwnerType.Local)
            ownerId = null;

        var product = new ProductCatalog
        {
            Id = id,
            Name = Normalize(name),
            Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim(),
            Price = price,
            IsActive = true, 
            
            OwnerType = ownerType,
            OwnerId = ownerType == OwnerType.External ? ownerId : null
        };

        await _repo.UpdateAsync(product, ct);
    }

    // ================= DELETE =================
    public Task DeleteAsync(Guid id, CancellationToken ct = default)
        => _repo.DeleteAsync(id, ct);

    // ================= VALIDATIONS =================
    private static void Validate(string name, decimal price)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("El nombre del producto es obligatorio.", nameof(name));

        if (price <= 0)
            throw new ArgumentException("El precio debe ser mayor a 0.", nameof(price));
    }

    private static string Normalize(string value)
        => value.Trim();
}