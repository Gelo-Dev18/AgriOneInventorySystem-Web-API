using AgriOneInventorySystem.Api.Services;
using AgriOneInventorySystem.Application.Common.Interfaces;

namespace AgriOneInventorySystem.Api
{
    public static class ApiServiceRegistration
    {
        public static IServiceCollection AddApiLayer(this IServiceCollection services)
        {
            services.AddScoped<IFileStorageService, FileStorageServices>();

            return services;
        }
    }
}
