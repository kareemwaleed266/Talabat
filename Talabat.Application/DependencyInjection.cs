using Microsoft.Extensions.DependencyInjection;
using Talabat.Application.Abstraction.Services;
using Talabat.Application.Mapping;
using Talabat.Application.Services;

namespace Talabat.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            // Auto Mapper Configurations
            //services.AddAutoMapper(Mapper => Mapper.AddProfile(new MapperProfile()));
            services.AddAutoMapper(typeof(MapperProfile));
            services.AddScoped(typeof(IServiceManager), typeof(ServiceManager));

            return services;
        }
    }
}
