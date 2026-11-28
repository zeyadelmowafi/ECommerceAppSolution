using ECommerce.Domain.Contracts;
using ECommerce.Infrastructure.DATA;
using ECommerce.Infrastructure.DataSeeding;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ECommerce.Infrastructure;

public static class InfrastructureServiceRegistration
{
    public static IServiceCollection AddInfrastructureServices(
        this IServiceCollection services,
        IConfiguration configuration,
        string contentRootPath)
    {
        var provider = configuration["DatabaseProvider"] ?? "Sqlite";
        var connectionString = configuration.GetConnectionString("DefaultConnection");

        if (provider.Equals("Sqlite", StringComparison.OrdinalIgnoreCase))
        {
            var sqliteConnection = new SqliteConnectionStringBuilder(connectionString);
            sqliteConnection.DataSource = Path.GetFullPath(sqliteConnection.DataSource, contentRootPath);
            Directory.CreateDirectory(Path.GetDirectoryName(sqliteConnection.DataSource)!);
            services.AddDbContext<StoreDbContext>(options => options.UseSqlite(sqliteConnection.ConnectionString));
        }
        else if (provider.Equals("SqlServer", StringComparison.OrdinalIgnoreCase))
        {
            services.AddDbContext<StoreDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("SqlServerConnection")));
        }
        else
        {
            throw new InvalidOperationException($"Unsupported database provider: {provider}");
        }

        services.AddScoped<IDataSeeder, CatalogDataSeeder>();
        return services;
    }
}
