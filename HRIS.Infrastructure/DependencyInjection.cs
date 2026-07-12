using HRIS.Application.Interfaces.Common;
using HRIS.Application.Interfaces.Repositories;
using HRIS.Infrastructure.Common;
using HRIS.Infrastructure.Context;
using HRIS.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace HRIS.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            var hrisDbConnectionString = configuration.GetConnectionString("HRIS");
            if (string.IsNullOrEmpty(hrisDbConnectionString)) 
                throw new InvalidOperationException("Empty HRIS database connection string");

            services.AddDbContext<HRISContext>(option =>
            {
                option.UseNpgsql(hrisDbConnectionString, npgsqlOptions =>
                {
                    npgsqlOptions.EnableRetryOnFailure(
                        maxRetryCount: 5,
                        maxRetryDelay: TimeSpan.FromSeconds(30),
                        errorCodesToAdd: null);
                })
                .UseSnakeCaseNamingConvention();
            });

            services.AddScoped<IPasswordHasher, PasswordHasher>();
            services.AddScoped<IJwtGenerator, JwtGenerator>();

            services.AddScoped<IUserRepo, UserRepo>();

            services.AddScoped<IHrisUow, HrisUow>();

            return services;
        }
    }
}
