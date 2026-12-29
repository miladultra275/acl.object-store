using OmidBank.Acl.ObjectStore.Core.Domain;

namespace OmidBank.Acl.ObjectStore.Core.Contracts.Storage;

public static class ObjectStoreBucketNames
{
    public static string FromService(string bucketPrefix, string serviceName) =>
        Domain.ObjectStoreBucketNames.FromService(bucketPrefix, serviceName);
}
