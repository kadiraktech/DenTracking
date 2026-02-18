using DenTracking.Data.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace DenTracking.Data.Factories;

public class DenTrackingDbContextFactory : IDesignTimeDbContextFactory<DenTrackingDbContext>
{
    public DenTrackingDbContext CreateDbContext(string[] args)
    {
        const string connectionStringName = "DefaultConnection";

        // EF Core tools run at design-time outside the ASP.NET host pipeline.
        // To resolve the same connection string as DenTracking.Web, build config from
        // appsettings.json + appsettings.{Environment}.json + environment variables.
        var environmentName =
            Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT")
            ?? Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT")
            ?? "Development";
        var webProjectPath = Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), "..", "DenTracking.Web"));

        if (!Directory.Exists(webProjectPath))
        {
            // Fallback for commands executed from solution root.
            webProjectPath = Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), "DenTracking.Web"));
        }

        var configuration = new ConfigurationBuilder()
            .SetBasePath(webProjectPath)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
            .AddJsonFile($"appsettings.{environmentName}.json", optional: true, reloadOnChange: false)
            .AddEnvironmentVariables()
            .Build();

        var connectionString = configuration.GetConnectionString(connectionStringName)
            ?? throw new InvalidOperationException($"ConnectionStrings:{connectionStringName} could not be resolved for EF design-time.");

        var optionsBuilder = new DbContextOptionsBuilder<DenTrackingDbContext>();
        optionsBuilder.UseSqlServer(connectionString);

        return new DenTrackingDbContext(optionsBuilder.Options);
    }
}
