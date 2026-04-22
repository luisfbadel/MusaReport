using Microsoft.EntityFrameworkCore;
using MusaReport.Domain.Entities;

namespace MusaReport.Infrastructure.Storage;

public sealed class MusaReportDbContext : DbContext
{
    public MusaReportDbContext(DbContextOptions<MusaReportDbContext> options) : base(options) { }
    public DbSet<Professional> Professionals => Set<Professional>();
    public DbSet<ProfessionalCommissionPolicy> ProfessionalCommissionPolicies => Set<ProfessionalCommissionPolicy>();
    public DbSet<Client> Clients => Set<Client>();
    public DbSet<ServiceCatalog> ServiceCatalogs => Set<ServiceCatalog>();
    public DbSet<ReportEntry> ReportEntries => Set<ReportEntry>();
    public DbSet<ReportEntryServiceCatalog> ReportEntryServices => Set<ReportEntryServiceCatalog>();
    public DbSet<ProductCatalog> ProductCatalogs => Set<ProductCatalog>();
    public DbSet<ExternalOwner> ExternalOwners => Set<ExternalOwner>();
    public DbSet<ReportEntryProductCatalog> ReportEntryProductCatalogs => Set<ReportEntryProductCatalog>();
    public DbSet<FinancialMovement> FinancialMovements => Set<FinancialMovement>();
    public DbSet<ExpenseCategory> ExpenseCategories => Set<ExpenseCategory>();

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

        modelBuilder.Entity<ProfessionalCommissionPolicy>(e =>
        {
            e.ToTable("ProfessionalCommissionPolicies");
            e.HasKey(x => x.Id);

            e.Property(x => x.ProfessionalId).IsRequired();
            e.Property(x => x.CommissionRate).HasPrecision(6, 4);

            e.Property(x => x.ValidFrom).IsRequired();
            e.Property(x => x.ValidTo);

            e.HasOne(x => x.Professional)
             .WithMany()
             .HasForeignKey(x => x.ProfessionalId)
             .OnDelete(DeleteBehavior.Cascade);

            e.HasIndex(x => new { x.ProfessionalId, x.ValidFrom });
            e.HasIndex(x => new { x.ProfessionalId, x.ValidTo });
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
            e.Property(x => x.CommissionRateSnapshot).HasPrecision(6, 4);
            e.Property(x => x.ProfessionalShareSnapshot).HasPrecision(18, 2);
            e.Property(x => x.LocalShareSnapshot).HasPrecision(18, 2);
        });

        modelBuilder.Entity<ProductCatalog>(e =>
        {
            e.ToTable("ProductCatalogs");

            e.HasKey(x => x.Id);

            e.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(120);

            e.Property(x => x.Description)
                .HasMaxLength(500);

            e.Property(x => x.Price)
                .HasPrecision(18, 2);

            e.Property(x => x.IsActive)
                .IsRequired();

            e.Property(x => x.CreatedAt)
                .IsRequired();

            e.Property(x => x.OwnerType)
                .IsRequired()
                .HasConversion<int>(); 

            e.HasOne(x => x.Owner)
                .WithMany(o => o.Products)
                .HasForeignKey(x => x.OwnerId)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasIndex(x => x.Name);
        });

        modelBuilder.Entity<ReportEntryProductCatalog>(e =>
        {
            e.ToTable("ReportEntryProductCatalogs");

            e.HasKey(x => x.Id);

            e.Property(x => x.ProductNameSnapshot)
                .HasMaxLength(200);

            e.Property(x => x.PriceSnapshot)
                .HasPrecision(18, 2);

            e.Property(x => x.TotalValue)
                .HasPrecision(18, 2);

            e.HasOne(x => x.ReportEntry)
                .WithMany(x => x.Products)
                .HasForeignKey(x => x.ReportEntryId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Expense>(e =>
        {
            e.ToTable("Expenses");

            e.HasKey(x => x.Id);

            e.Property(x => x.Amount).IsRequired();
            e.Property(x => x.Date).IsRequired();

            e.Property(x => x.Observation).HasMaxLength(200);
            e.Property(x => x.Type).IsRequired();

            e.HasOne(x => x.ExpenseCategory)
             .WithMany()
             .HasForeignKey(x => x.ExpenseCategoryId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<ExpenseCategory>(e =>
        {
            e.ToTable("ExpenseCategories");

            e.HasKey(x => x.Id);

            e.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(100);

            e.Property(x => x.IsActive)
                .IsRequired();

            e.HasIndex(x => x.Name).IsUnique();
        });

        modelBuilder.Entity<FinancialMovement>(e =>
        {
            e.ToTable("FinancialMovements");

            e.HasKey(x => x.Id);

            e.Property(x => x.Date)
                .IsRequired();

            e.Property(x => x.Amount)
                .IsRequired()
                .HasColumnType("decimal(18,2)");

            e.Property(x => x.Type)
                .IsRequired();

            e.Property(x => x.ExpenseCategoryId)
                .IsRequired();

            e.Property(x => x.Observation)
                .HasMaxLength(100);

            e.Property(x => x.Origin)
                .IsRequired();

            e.HasOne<ExpenseCategory>()
               .WithMany()
               .HasForeignKey(x => x.ExpenseCategoryId)
               .OnDelete(DeleteBehavior.Restrict);

            e.HasIndex(x => x.Date);
            e.HasIndex(x => x.Type);
            e.HasIndex(x => x.ReferenceId);
            e.HasIndex(x => x.ExpenseCategoryId); 
        });

    }
}