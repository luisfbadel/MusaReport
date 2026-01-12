using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using System;
using System.IO;

namespace MusaReport.Infrastructure.Storage;

public sealed class MusaReportDbContextFactory : IDesignTimeDbContextFactory<MusaReportDbContext>
{
    public MusaReportDbContext CreateDbContext(string[] args)
    {
        var basePath = ResolveBasePath();

        var configuration = new ConfigurationBuilder()
            .SetBasePath(basePath)
            .AddJsonFile("appsettings.json", optional: false)
            .AddEnvironmentVariables()
            .Build();

        var cs = configuration.GetConnectionString("MusaReportDb");
        if (string.IsNullOrWhiteSpace(cs))
            throw new InvalidOperationException("Missing ConnectionStrings:MusaReportDb in appsettings.json");

        var options = new DbContextOptionsBuilder<MusaReportDbContext>()
            .UseSqlServer(cs)
            .Options;

        return new MusaReportDbContext(options);
    }

    private static string ResolveBasePath()
    {
        var dir = Directory.GetCurrentDirectory();

        while (!string.IsNullOrWhiteSpace(dir))
        {
            var presentationPath = Path.Combine(dir, "MusaReport.Presentation");
            var appsettingsPath = Path.Combine(presentationPath, "appsettings.json");
            if (File.Exists(appsettingsPath))
                return presentationPath;

            dir = Directory.GetParent(dir)?.FullName;
        }

        throw new DirectoryNotFoundException("Could not find MusaReport.Presentation/appsettings.json from current directory.");
    }
}