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
using QuestPDF.Infrastructure;
using System;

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

                // Services
                services.AddScoped<ProfessionalService>();
                services.AddScoped<ClientService>();
                services.AddScoped<ServiceCatalogService>();
                services.AddScoped<ReportService>();
                services.AddScoped<ProductCatalogService>();
                services.AddScoped<ProfessionalCommissionService>();
                services.AddTransient<CommissionsExportService>();
                services.AddScoped<ExternalOwnerService>();


                // Navigation
                services.AddSingleton<NavigationService>();
                services.AddSingleton<INavigationService, NavigationService>();

                // ViewModels
                services.AddTransient<ProfessionalsViewModel>();
                services.AddTransient<ClientsViewModel>();
                services.AddTransient<ServicesViewModel>();
                services.AddTransient<ReportsCreateViewModel>();
                services.AddTransient<ReportListViewModel>();
                services.AddTransient<CommissionsViewModel>();
                services.AddTransient<ProductCatalogViewModel>();

                services.AddTransient<MainWindow>();
            })
            .Build();

        using var scope = Host.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<MusaReportDbContext>();
        db.Database.Migrate();
    }

    protected override void OnLaunched(LaunchActivatedEventArgs args)
    {
        MainWindow = Host.Services.GetRequiredService<MainWindow>();
        MainWindow.Activate();
    }
}