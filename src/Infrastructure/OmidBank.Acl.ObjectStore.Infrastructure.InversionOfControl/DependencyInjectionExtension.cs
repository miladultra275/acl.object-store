using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OmidBank.Acl.ObjectStore.Core.ApplicationService;
using OmidBank.Acl.ObjectStore.Infrastructure.Services;

namespace OmidBank.Acl.ObjectStore.Infrastructure.InversionOfControl;

public static class DependencyInjectionExtension
{
    public static IServiceCollection AddObjectStoreAcl(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddObjectStorageBackend(configuration);
        services.AddApplicationServices();
        return services;
    }
}
