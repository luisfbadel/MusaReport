using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.UI.Xaml;
using MusaReport.Application.Ports;
using MusaReport.Application.Services;
using MusaReport.Infrastructure.Repositories;
using MusaReport.Infrastructure.Storage;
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

                // Services
                services.AddScoped<ProfessionalService>();
                services.AddScoped<ClientService>();
                services.AddScoped<ServiceCatalogService>();

                // View Models
                services.AddTransient<ViewModels.ProfessionalsViewModel>();
                services.AddTransient<ViewModels.ClientsViewModel>();
                services.AddTransient<ViewModels.ServicesViewModel>();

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