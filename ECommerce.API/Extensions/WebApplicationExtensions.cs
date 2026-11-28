using ECommerce.Domain.Contracts;

namespace ECommerce.API.Extensions;

public static class WebApplicationExtensions
{
    public static async Task SeedAndMigrateDataAsync(this WebApplication app)
    {
        await using var scope = app.Services.CreateAsyncScope();
        var dataSeeder = scope.ServiceProvider.GetRequiredService<IDataSeeder>();
        await dataSeeder.SeedDataAsync();
    }
}
