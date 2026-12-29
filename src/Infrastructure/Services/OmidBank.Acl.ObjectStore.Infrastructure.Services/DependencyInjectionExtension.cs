using Amazon.S3;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OmidBank.Acl.ObjectStore.Core.Contracts.Storage;

namespace OmidBank.Acl.ObjectStore.Infrastructure.Services;

public static class DependencyInjectionExtension
{
    public static IServiceCollection AddObjectStorageBackend(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<ObjectStorageBackendOptions>(
            configuration.GetSection(ObjectStorageBackendOptions.SectionName));
        services.AddSingleton<IAmazonS3>(provider =>
        {
            var options = provider.GetRequiredService<Microsoft.Extensions.Options.IOptions<ObjectStorageBackendOptions>>().Value;
            var config = new AmazonS3Config
            {
                ServiceURL = options.ServiceUrl,
                ForcePathStyle = options.ForcePathStyle,
                AuthenticationRegion = options.Region
            };
            return new AmazonS3Client(options.AccessKey, options.SecretKey, config);
        });
        services.AddScoped<IObjectStorageBackend, S3ObjectStorageBackend>();
        return services;
    }
}
