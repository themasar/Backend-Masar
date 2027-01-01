using Masar.Assessment.Infrastructure.Data.Interceptors;
using Masar.Learning.Application.Common.Interfaces;
using Masar.Learning.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Masar.Learning.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddLearningInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("MasarDatabase")
            ?? throw new InvalidOperationException(
                "Connection string 'MasarDatabase' was not found.");

        services.AddDbContext<LearningDbContext>((serviceProvider, options) =>
        {
            options.UseNpgsql(connectionString)
                .UseSnakeCaseNamingConvention()
                .AddInterceptors(
                    serviceProvider.GetRequiredService<AuditableEntityInterceptor>());
        });

        services.AddScoped<ILearningDbContext>(
            serviceProvider => serviceProvider.GetRequiredService<LearningDbContext>());

        return services;
    }
}