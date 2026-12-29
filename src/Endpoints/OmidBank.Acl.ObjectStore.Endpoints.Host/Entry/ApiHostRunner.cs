using OmidBank.Acl.ObjectStore.Endpoints.Host.HealthCheck;
using OmidBank.Acl.ObjectStore.Endpoints.Host.IoC;
using OmidBank.Acl.ObjectStore.Endpoints.WebApi.Controllers;
using Scalar.AspNetCore;

namespace OmidBank.Acl.ObjectStore.Endpoints.Host.Entry;

public static class ApiHostRunner
{
    public static void ConfigureServices(WebApplicationBuilder builder)
    {
        builder.Services.InitializeHost(builder.Configuration);
        builder.Services.AddObjectStoreHealthChecks();
        builder.Services
            .AddControllers()
            .AddNewtonsoftJson()
            .AddApplicationPart(typeof(ObjectsController).Assembly);
        builder.Services.AddOpenApi();
    }

    public static void ConfigurePipeline(WebApplication app)
    {
        app.UseHttpsRedirection();
        app.UseCors(policy => policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
        app.MapControllers();
        app.AddHealthCheckFeature();
        app.MapOpenApi();
        app.MapScalarApiReference();
    }
}
