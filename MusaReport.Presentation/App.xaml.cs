using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.UI.Xaml;
using MusaReport.Application.Ports;
using MusaReport.Application.Services;
using MusaReport.Infrastructure.Repositories;
using MusaReport.Infrastructure.Storage;
using MusaReport.Presentation.Services;
using MusaReport.Presentation.ViewModels;
using MusaReport.Presentation.ViewModels.Dashboard;
using QuestPDF.Infrastructure;
using System;
using System.Threading.Tasks;
using WinUIApplication = Microsoft.UI.Xaml.Application;

namespace MusaReport.Presentation;

public partial class App : WinUIApplication
{
    public static IHost Host { get; private set; } = null!;
    public static Window MainWindow { get; private set; } = null!;


    public App()
    {
        InitializeComponent();
        QuestPDF.Settings.License = LicenseType.Community;

        Host = Microsoft.Extensions.Hosting.Host
            .CreateDefaultBuilder()
            .ConfigureAppConfiguration((ctx, cfg) =>
            {
                cfg.SetBasePath(AppContext.BaseDirectory);
                cfg.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
                cfg.AddEnvironmentVariables();
            })
            .ConfigureServices((context, services) =>
            {
                var cs = context.Configuration.GetConnectionString("MusaReportDb")
                         ?? throw new InvalidOperationException("Missing ConnectionStrings:MusaReportDb in appsettings.json");

                services.AddDbContext<MusaReportDbContext>(opt => opt.UseSqlServer(cs));

                // Repositories 
                services.AddScoped<IProfessionalRepository, EfProfessionalRepository>();
                services.AddScoped<IClientRepository, EfClientRepository>();
                services.AddScoped<IServiceCatalogRepository, EfServiceCatalogRepository>();
                services.AddScoped<IReportRepository, EfReportRepository>();
                services.AddScoped<IProfessionalCommissionPolicyRepository, EfProfessionalCommissionPolicyRepository>();
                services.AddScoped<IProductCatalogRepository, EfProductCatalogRepository>();
                services.AddScoped<IExternalOwnerRepository, EfExternalOwnerRepository>();
                services.AddScoped<IFinancialMovementRepository, EfFinancialMovementRepository>();
                services.AddScoped<IFinancialMovementService, FinancialMovementService>();
                services.AddScoped<IExpenseRepository, EfExpenseRepository>();
                services.AddScoped<IExpenseService, ExpenseService>();
                services.AddScoped<IExpenseCategoryRepository, EfExpenseCategoryRepository>();
                services.AddScoped<IExpenseCategoryService, ExpenseCategoryService>();
                services.AddScoped<IUnitOfWork, UnitOfWork>();

                // Services
                services.AddScoped<ProfessionalService>();
                services.AddScoped<ClientService>();
                services.AddScoped<ServiceCatalogService>();
                services.AddScoped<ReportService>();
                services.AddScoped<ProductCatalogService>();
                services.AddScoped<ProfessionalCommissionService>();
                services.AddTransient<CommissionsExportService>();
                services.AddScoped<ExternalOwnerService>();
                services.AddScoped<ExpenseService>();
                services.AddScoped<FinancialMovementService>();
                services.AddScoped<FinancialReportService>();
                services.AddScoped<FinancialSummaryService>();


                // Navigation
                services.AddSingleton<NavigationService>();
                services.AddSingleton<INavigationService>(sp => sp.GetRequiredService<NavigationService>());

                // ViewModels
                services.AddTransient<ProfessionalsViewModel>();
                services.AddTransient<ClientsViewModel>();
                services.AddTransient<ServicesViewModel>();
                services.AddTransient<ReportsCreateViewModel>();
                services.AddTransient<ReportListViewModel>();
                services.AddTransient<CommissionsViewModel>();
                services.AddTransient<ProductCatalogViewModel>();
                services.AddTransient<ExpenseViewModel>();
                services.AddTransient<FinancialSummaryViewModel>();
                services.AddTransient<ExpenseCategoryViewModel>();
                services.AddTransient<MainWindow>();
                services.AddTransient<FinancialAnalyticsService>();
                services.AddTransient<MonthlyIncomeViewModel>();
                services.AddTransient<TopEmployeesViewModel>();
                services.AddTransient<GrowthViewModel>();
                services.AddTransient<DashboardViewModel>();
                services.AddTransient<ExternalOwnerViewModel>();
            })
            .Build();

        using var scope = Host.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<MusaReportDbContext>();
        db.Database.Migrate();
    }

    protected override async void OnLaunched(LaunchActivatedEventArgs args)
    {
        await InitializeAsync();
        MainWindow = Host.Services.GetRequiredService<MainWindow>();
        MainWindow.Activate();
    }

    private async Task InitializeAsync()
    {
        using var scope = Host.Services.CreateScope();

        var categoryRepo = scope.ServiceProvider.GetRequiredService<IExpenseCategoryRepository>();

        await DataSeeder.SeedAsync(categoryRepo);
    }
}