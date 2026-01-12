using Microsoft.EntityFrameworkCore;
using MusaReport.Domain.Entities;

namespace MusaReport.Infrastructure.Storage;

public sealed class MusaReportDbContext : DbContext
{
    public MusaReportDbContext(DbContextOptions<MusaReportDbContext> options) : base(options) { }

    public DbSet<Professional> Professionals => Set<Professional>();
    public DbSet<Client> Clients => Set<Client>();
    public DbSet<ServiceCatalog> ServiceCatalogs => Set<ServiceCatalog>();
    public DbSet<ReportEntry> ReportEntries => Set<ReportEntry>();
    public DbSet<ReportEntryServiceCatalog> ReportEntryServices => Set<ReportEntryServiceCatalog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Professional>(e =>
        {
            e.ToTable("Professionals");
            e.HasKey(x => x.Id);

            e.Property(x => x.FirstName).IsRequired().HasMaxLength(80);
            e.Property(x => x.MiddleName).HasMaxLength(80);

            e.Property(x => x.LastName1).IsRequired().HasMaxLength(80);
            e.Property(x => x.LastName2).HasMaxLength(80);

            e.Property(x => x.DocumentType).IsRequired();
            e.Property(x => x.DocumentNumber).IsRequired().HasMaxLength(40);

            e.Property(x => x.Email).IsRequired().HasMaxLength(160);
            e.Property(x => x.Phone).IsRequired().HasMaxLength(30);

            e.Property(x => x.Address).HasMaxLength(200);

            e.HasIndex(x => new { x.DocumentType, x.DocumentNumber }).IsUnique();
            e.HasIndex(x => x.Email).IsUnique();
            e.HasIndex(x => x.Phone).IsUnique();
        });

        modelBuilder.Entity<Client>(e =>
        {
            e.ToTable("Clients");
            e.HasKey(x => x.Id);

            e.Property(x => x.FirstName).IsRequired().HasMaxLength(80);
            e.Property(x => x.MiddleName).HasMaxLength(80);

            e.Property(x => x.LastName1).IsRequired().HasMaxLength(80);
            e.Property(x => x.LastName2).HasMaxLength(80);

            e.Property(x => x.DocumentType).IsRequired();
            e.Property(x => x.DocumentNumber).IsRequired().HasMaxLength(40);

            e.Property(x => x.Email).IsRequired().HasMaxLength(160);
            e.Property(x => x.Phone).IsRequired().HasMaxLength(30);

            e.Property(x => x.Address).HasMaxLength(200);

            e.HasIndex(x => new { x.DocumentType, x.DocumentNumber }).IsUnique();
            e.HasIndex(x => x.Email).IsUnique();
            e.HasIndex(x => x.Phone).IsUnique();
        });

        modelBuilder.Entity<ServiceCatalog>(e =>
        {
            e.ToTable("ServiceCatalogs");
            e.HasKey(x => x.Id);

            e.Property(x => x.Name).IsRequired().HasMaxLength(120);
            e.Property(x => x.Description).HasMaxLength(500);

            e.Property(x => x.DurationMinutes).IsRequired();
            e.Property(x => x.Price).HasColumnType("decimal(18,2)");

            e.Property(x => x.Category).HasMaxLength(120);
            e.Property(x => x.IsActive).IsRequired();

            e.HasIndex(x => x.Name);
            e.HasIndex(x => x.Category);
        });

        modelBuilder.Entity<ReportEntry>(e =>
        {
            e.HasKey(x => x.Id);

            e.HasMany(x => x.Services)
             .WithOne(x => x.ReportEntry)
             .HasForeignKey(x => x.ReportEntryId)
             .OnDelete(DeleteBehavior.Cascade);

            e.Property(x => x.TotalValue).HasPrecision(18, 2);

            e.HasIndex(x => x.ServiceDate);
            e.HasIndex(x => x.CreatedAt);
        });

        modelBuilder.Entity<ReportEntryServiceCatalog>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.PriceSnapshot).HasPrecision(18, 2);
            e.Property(x => x.ServiceNameSnapshot).HasMaxLength(200);
        });
    }
}