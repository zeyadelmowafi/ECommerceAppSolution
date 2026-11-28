# ECommerceAppSolution — Start Here

This is the new, separate solution for API Session 01. Open `ECommerceAppSolution.sln` in Visual Studio. In Solution Explorer, expand **Session 01 - Start Here** for direct links to the main source files, or expand any of the four projects to browse the complete code.

## What is included from the lessons

- Four projects following the Onion Architecture: Domain, Application, Infrastructure, and API.
- Product, ProductBrand, and ProductType entities with the relationships shown in the lesson.
- EF Core SQL Server context and Fluent API configuration for product constraints and foreign keys.
- Initial database migration and startup seeding from the supplied JSON files.
- API fundamentals and architecture are covered by the attached session materials; the product endpoints are listed as future work and are not implemented in these five clips.

## Main code files

- `ECommerce.Domain/Entities/Common/BaseEntity.cs`
- `ECommerce.Domain/Entities/Products/Product.cs`
- `ECommerce.Domain/Entities/Products/ProductBrand.cs`
- `ECommerce.Domain/Entities/Products/ProductType.cs`
- `ECommerce.Domain/Contracts/IDataSeeder.cs`
- `ECommerce.Infrastructure/DATA/StoreDbContext.cs`
- `ECommerce.Infrastructure/DATA/Configurations/ProductConfigurations.cs`
- `ECommerce.Infrastructure/DATA/Migrations/` — initial migration and model snapshot.
- `ECommerce.Infrastructure/DataSeeding/CatalogDataSeeder.cs`
- `ECommerce.Infrastructure/InfrastructureServiceRegistration.cs`
- `ECommerce.API/Program.cs`
- `ECommerce.API/Extensions/WebApplicationExtensions.cs`
- `ECommerce.API/DataSeed/` — the provided `brands.json`, `types.json`, and `products.json`.

The default setup uses a new SQLite file at `ECommerce.API/App_Data/ECommerceAppSession01.db`, so the API and sample data run without a SQL Server installation. The SQL Server provider, connection string, and `InitialCreate` migration from the lesson are also included; set `DatabaseProvider` to `SqlServer` in `ECommerce.API/appsettings.json` on a machine with SQL Server to use them.

The solution includes an `ECommerce API` launch profile that starts the API project from Visual Studio. If it isn't shown in Visual Studio's launch dropdown, right-click `ECommerce.API` in Solution Explorer and choose **Set as Startup Project**.
