namespace OmidBank.Acl.ObjectStore.Core.Contracts.Storage;

public sealed class ObjectStorageBackendOptions
{
    public const string SectionName = "ObjectStorage";

    public string ServiceUrl { get; set; } = "http://localhost:9000";

    public string AccessKey { get; set; } = string.Empty;

    public string SecretKey { get; set; } = string.Empty;

    /// <summary>
    /// Prefix for per-service buckets: {BucketPrefix}-{normalizedServiceName}.
    /// </summary>
    public string BucketPrefix { get; set; } = "omidbank";

    public string Region { get; set; } = "us-east-1";

    public bool ForcePathStyle { get; set; } = true;

    /// <summary>
    /// When true, ACL creates {BucketPrefix}-{serviceName} on first use if missing (MinIO/lab friendly).
    /// </summary>
    public bool AutoCreateBucket { get; set; } = true;

    public string? AllowedKeyPrefix { get; set; }
}
