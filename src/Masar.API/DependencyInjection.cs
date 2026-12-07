using Masar.API.OpenApi.Transformer;
using Masar.API.OpenApi.Transformers;
using Masar.API.Services;
using Masar.Identity.Application;
using Masar.Identity.Application.Common.Interfaces;
using Masar.Identity.Infrastructure;
using Masar.SharedKernel.Abstractions.Interfaces;

namespace Masar.API
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddPresentation(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            services.AddControllers();

            services.AddHttpContextAccessor();
            services.AddOpenApi(options =>
            {
                options.AddDocumentTransformer<BearerSecuritySchemeTransformer>();
                options.AddOperationTransformer<BearerSecuritySchemeTransformer>();
                options.AddDocumentTransformer<VersionInfoTransformer>();
            });
            services.AddScoped<IUser, CurrentUser>();

            services.AddIdentityApplication();

            services.AddIdentityInfrastructure(configuration);

            return services;
        }
    }
}
