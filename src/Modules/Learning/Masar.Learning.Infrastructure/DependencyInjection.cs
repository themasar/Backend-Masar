using Masar.Learning.Application.Common.Interfaces;
using Masar.Learning.Infrastructure.Data;
using Masar.Learning.Infrastructure.Data.Interceptors;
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

        services.AddScoped<LearningAuditableEntityInterceptor>();

        services.AddDbContext<LearningDbContext>((serviceProvider, options) =>
        {
            options.UseNpgsql(connectionString, npgsql =>
                    npgsql.MigrationsHistoryTable("__LearningMigrationsHistory"))
                .UseSnakeCaseNamingConvention()
                .AddInterceptors(
                    serviceProvider.GetRequiredService<LearningAuditableEntityInterceptor>());
        });

        services.AddScoped<ILearningDbContext>(
            serviceProvider => serviceProvider.GetRequiredService<LearningDbContext>());

        return services;
    }
}