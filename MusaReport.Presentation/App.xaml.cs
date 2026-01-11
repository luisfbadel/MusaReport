using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.UI.Xaml;
using System.IO;
using Windows.Storage;

using WinUIApplication = Microsoft.UI.Xaml.Application;

using MusaReport.Application.Ports;
using MusaReport.Application.Services;
using MusaReport.Infrastructure.Repositories;
using MusaReport.Infrastructure.Storage;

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
            .ConfigureServices(services =>
            {
                var basePath = Path.Combine(ApplicationData.Current.LocalFolder.Path, "data");

                services.AddSingleton(new JsonFileStore(basePath));

                // Repositories
                services.AddSingleton<IProfessionalRepository, JsonProfessionalRepository>();
                services.AddSingleton<IClientRepository, JsonClientRepository>();
                services.AddSingleton<IServiceRepository, JsonServiceRepository>();

                // Services
                services.AddSingleton<ProfessionalService>();
                services.AddSingleton<ClientService>();
                services.AddSingleton<ServiceCatalogService>();

                //View Models
                services.AddTransient<ViewModels.ProfessionalsViewModel>();
                services.AddTransient<ViewModels.ClientsViewModel>();
                services.AddTransient<ViewModels.ServicesViewModel>();

                services.AddTransient<MainWindow>();
            })
            .Build();
    }

    protected override void OnLaunched(LaunchActivatedEventArgs args)
    {
        MainWindow = Host.Services.GetRequiredService<MainWindow>();
        MainWindow.Activate();
    }
}