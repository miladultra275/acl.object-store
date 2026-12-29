using OmidBank.Acl.ObjectStore.Infrastructure.InversionOfControl;
using OmidBank.Common;

namespace OmidBank.Acl.ObjectStore.Endpoints.Host.IoC;

public static class IoCInitialization
{
    public static IServiceCollection InitializeHost(this IServiceCollection services, IConfiguration configuration)
    {
        DependencyInjection.Initialize(services, configuration);
        services.AddObjectStoreAcl(configuration);
        return services;
    }
}
