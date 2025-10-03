using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Talabat.Application.Abstraction.Services;
using Talabat.Application.Services;
using Talabat.Domain.Contracts;
using Talabat.Infrastructure.persistence.Data;

namespace Talabat.Infrastructure.persistence
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddPersistenceServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<StoreContext>(options =>
            {
                options
                .UseLazyLoadingProxies()
                .UseSqlServer(configuration.GetConnectionString("DefaultConnection"),
                    sqlOptions =>
                    {
                        sqlOptions.MigrationsAssembly("Talabat.Infrastructure.persistence");
                    });
            }/*, ServiceLifetime.Scoped, ServiceLifetime.Scoped*/);

            services.AddScoped<IStoreContextInitializer, StoreContextInitializer>();
            //services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            services.AddScoped<IUnitOfWork, UnitOfWork.UnitOfWork>();
            //services.AddScoped<IServiceManager, ServiceManager>();
            return services;
        }
    }
}
