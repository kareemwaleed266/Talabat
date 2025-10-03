using System.Text.Json;
using Talabat.Domain.Contracts;
using Talabat.Domain.Entities.Product;

namespace Talabat.Infrastructure.persistence.Data
{
    public class StoreContextInitializer(StoreContext _storeContext) : IStoreContextInitializer
    {
        public async Task InitializeAsync()
        {
            var pendingMigrations = await _storeContext.Database.GetPendingMigrationsAsync();
            if (pendingMigrations.Any())
                await _storeContext.Database.MigrateAsync();
        }

        public async Task SeedAsync()
        {
            if (!_storeContext.Brands.Any())
            {
                var brandsJson = await File.ReadAllTextAsync("../Talabat.Infrastructure.persistence/Data/Seed/brands.json");
                var brands = JsonSerializer.Deserialize<List<ProductBrand>>(brandsJson);

                if (brands?.Count > 0)
                {
                    //foreach (var brand in brands)
                    //{
                    //    await _storeContext.Brands.AddAsync(brand);
                    //}
                    await _storeContext.Brands.AddRangeAsync(brands);
                    await _storeContext.SaveChangesAsync();
                }
            }

            if (!_storeContext.Categories.Any())
            {
                var categoriesJson = await File.ReadAllTextAsync("../Talabat.Infrastructure.persistence/Data/Seed/categories.json");
                var categories = JsonSerializer.Deserialize<List<ProductCategory>>(categoriesJson);

                if (categories?.Count > 0)
                {
                    //foreach (var category in categories)
                    //{
                    //    await     _storeContext.Categories.AddAsync(category);
                    //}
                    await _storeContext.Categories.AddRangeAsync(categories);

                    await _storeContext.SaveChangesAsync();
                }
            }

            if (!_storeContext.Products.Any())
            {
                var productsJson = await File.ReadAllTextAsync("../Talabat.Infrastructure.persistence/Data/Seed/products.json");
                var products = JsonSerializer.Deserialize<List<Product>>(productsJson);

                if (products?.Count > 0)
                {
                    foreach (var product in products)
                    {
                        await _storeContext.Products.AddAsync(product);
                    }
                    await _storeContext.SaveChangesAsync();
                }
            }
        }
    }
}
