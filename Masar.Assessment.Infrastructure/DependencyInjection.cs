using Masar.Assessment.Application.Common.Interfaces;
using Masar.Assessment.Infrastructure.Data;
using Masar.Assessment.Infrastructure.Data.Interceptors;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;

namespace Masar.Assessment.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddAssessmentInfrastructure(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException(
                    "Connection string 'DefaultConnection' was not found.");

            services.AddScoped<AuditableEntityInterceptor>();

            services.AddDbContext<AssessmentDbContext>((serviceProvider, options) =>
            {
                options.UseNpgsql(connectionString)
                    .UseSnakeCaseNamingConvention()
                    .AddInterceptors(
                        serviceProvider.GetRequiredService<AuditableEntityInterceptor>());
            });

            services.AddScoped<IAssessmentDbContext>(
                serviceProvider => serviceProvider.GetRequiredService<AssessmentDbContext>());

            return services;
        }
    }
}
