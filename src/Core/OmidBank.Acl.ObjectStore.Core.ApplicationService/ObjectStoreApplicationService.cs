using OmidBank.Acl.ObjectStore.Core.Contracts.Storage;
using OmidBank.Common.Models.Read.Results;
using OmidBank.Services.ObjectStore.Request;
using OmidBank.Services.ObjectStore.Response;

namespace OmidBank.Acl.ObjectStore.Core.ApplicationService;

public sealed class ObjectStoreApplicationService(IObjectStorageBackend backend) : IObjectStoreApplicationService
{
    public Task<Result<ObjectStorePutResponse>> PutAsync(
        PutObjectStoreRequest request,
        CancellationToken cancellationToken) =>
        backend.PutAsync(request, cancellationToken);

    public Task<Result<ObjectStoreGetResponse>> GetAsync(
        GetObjectStoreRequest request,
        CancellationToken cancellationToken) =>
        backend.GetAsync(request, cancellationToken);

    public Task<Result<bool>> DeleteAsync(
        DeleteObjectStoreRequest request,
        CancellationToken cancellationToken) =>
        backend.DeleteAsync(request, cancellationToken);

    public Task<Result<ObjectStorePresignResponse>> PresignGetAsync(
        PresignObjectStoreRequest request,
        CancellationToken cancellationToken) =>
        backend.PresignGetAsync(request, cancellationToken);

    public Task<Result<ObjectStorePresignResponse>> PresignPutAsync(
        PresignObjectStoreRequest request,
        CancellationToken cancellationToken) =>
        backend.PresignPutAsync(request, cancellationToken);
}
