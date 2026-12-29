using Microsoft.Extensions.DependencyInjection;

namespace OmidBank.Acl.ObjectStore.Core.ApplicationService;

public static class DependencyInjectionExtension
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<IObjectStoreApplicationService, ObjectStoreApplicationService>();
        return services;
    }
}
