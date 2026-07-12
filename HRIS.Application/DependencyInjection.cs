using HRIS.Application.Interfaces.Services;
using HRIS.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace HRIS.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddScoped<IAuthService, AuthService>();

            return services;
        }
    }
}
