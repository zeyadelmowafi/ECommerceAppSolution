using ECommerce.API.Extensions;
using ECommerce.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Register services from the Infrastructure plugin.
builder.Services.AddInfrastructureServices(builder.Configuration, builder.Environment.ContentRootPath);

var app = builder.Build();

await app.SeedAndMigrateDataAsync();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
