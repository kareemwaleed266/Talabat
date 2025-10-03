using Talabat.Domain.Contracts;
using Talabat.Infrastructure.persistence.Data;

namespace Talabat.APIs.Extensions
{
    public static class InitializerExtension
    {
        public static async Task<WebApplication> InitializeStoreAsync(this WebApplication app)
        {
            var scope = app.Services.CreateAsyncScope();
            var services = scope.ServiceProvider;
            
            var storeContextInitializer = services.GetRequiredService<IStoreContextInitializer>();
            var logger = services.GetRequiredService<ILogger<Program>>();
           
            try
            {
                await storeContextInitializer.InitializeAsync();
                await storeContextInitializer.SeedAsync();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An error occurred during migration or seeding");
            }
            finally
            {
                await scope.DisposeAsync();
            }
            return app;
        }
    }
}
