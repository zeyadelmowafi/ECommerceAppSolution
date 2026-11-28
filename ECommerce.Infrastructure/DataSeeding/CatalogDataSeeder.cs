using System.Text.Json;
using ECommerce.Domain.Contracts;
using ECommerce.Domain.Entities.Common;
using ECommerce.Domain.Entities.Products;
using ECommerce.Infrastructure.DATA;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace ECommerce.Infrastructure.DataSeeding;

internal sealed class CatalogDataSeeder(
    StoreDbContext dbContext,
    ILogger<CatalogDataSeeder> logger) : IDataSeeder
{
    public async Task SeedDataAsync(CancellationToken ct = default)
    {
        try
        {
            if (dbContext.Database.IsSqlite())
            {
                await dbContext.Database.EnsureCreatedAsync(ct);
            }
            else
            {
                var pendingMigrations = await dbContext.Database.GetPendingMigrationsAsync(ct);
                if (pendingMigrations.Any())
                {
                    await dbContext.Database.MigrateAsync(ct);
                }
            }

            var seedRoot = Path.Combine(AppContext.BaseDirectory, "DataSeed");

            await SeedIfEmptyAsync<ProductBrand, int>(seedRoot, "brands.json", ct);
            await SeedIfEmptyAsync<ProductType, int>(seedRoot, "types.json", ct);
            await SeedIfEmptyAsync<Product, int>(seedRoot, "products.json", ct);

            var result = await dbContext.SaveChangesAsync(ct);
            if (result > 0)
            {
                logger.LogInformation("{RowsAdded} Rows Added", result);
            }
            else
            {
                logger.LogInformation("Database Already Seeded");
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "{Message}", ex.Message);
        }
    }

    private async Task SeedIfEmptyAsync<T, TKey>(
        string rootPath,
        string fileName,
        CancellationToken ct)
        where T : BaseEntity<TKey>
    {
        if (await dbContext.Set<T>().AnyAsync(ct))
        {
            logger.LogInformation("Table Already Has Data");
            return;
        }

        var filePath = Path.Combine(rootPath, fileName);
        if (!File.Exists(filePath))
        {
            logger.LogWarning("File {FileName} Is Not Exist", fileName);
            return;
        }

        await using var fileStream = File.OpenRead(filePath);
        var items = await JsonSerializer.DeserializeAsync<List<T>>(
            fileStream,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true },
            ct);

        if (items?.Any() == true)
        {
            dbContext.Set<T>().AddRange(items);
        }
    }
}
