using Masar.Identity.Application.Common.Interfaces;
using Masar.Identity.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Masar.Identity.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddIdentityInfrastructure(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("MasarDatabase");

            ArgumentNullException.ThrowIfNull(connectionString);

            services.AddDbContext<IdentityDbContext>(options =>
            {
                options
                    .UseNpgsql(connectionString)
                    .UseSnakeCaseNamingConvention();
            });

            services.AddScoped<IIdentityDbContext>(
                provider => provider.GetRequiredService<IdentityDbContext>());

            return services;
        }
    }
}
