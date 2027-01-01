using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace Masar.Assessment.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddAssessmentApplication(this IServiceCollection services)
    {
        var assembly = Assembly.GetExecutingAssembly();

        services.AddValidatorsFromAssembly(assembly);

        services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssembly(assembly));

        return services;
    }
}
