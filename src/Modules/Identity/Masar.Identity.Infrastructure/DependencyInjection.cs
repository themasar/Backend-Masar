using Masar.Identity.Application.Common.Interfaces;
using Masar.Identity.Infrastructure.Data;
using Masar.Identity.Infrastructure.Data.Interceptors;
using Masar.Identity.Infrastructure.Services;
using Masar.SharedKernel.Abstractions.Interfaces;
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

            services.AddSingleton(TimeProvider.System);

            services.AddScoped<AuditableEntityInterceptor>();

            services.AddDbContext<IdentityDbContext>((provider, options) =>
            {
                options
                    .UseNpgsql(connectionString)
                    .UseSnakeCaseNamingConvention()
                    .AddInterceptors(
                        provider.GetRequiredService<AuditableEntityInterceptor>());
            });

            services.AddScoped<IIdentityDbContext>(
                provider => provider.GetRequiredService<IdentityDbContext>());

            services.AddScoped<IUserProfileQuery, UserProfileQuery>();
            return services;
        }
    }
}
