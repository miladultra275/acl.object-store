namespace OmidBank.Acl.ObjectStore.Endpoints.Host.HealthCheck;

public static class HealthCheckExtension
{
    public static IServiceCollection AddObjectStoreHealthChecks(this IServiceCollection services)
    {
        services.AddHealthChecks();
        return services;
    }

    public static WebApplication AddHealthCheckFeature(this WebApplication app)
    {
        app.MapHealthChecks("/health/live");
        app.MapHealthChecks("/health/ready");
        return app;
    }
}
