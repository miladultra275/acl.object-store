using OmidBank.Common.Models.Read.Results;
using OmidBank.Services.ObjectStore.Request;
using OmidBank.Services.ObjectStore.Response;

namespace OmidBank.Acl.ObjectStore.Core.ApplicationService;

public interface IObjectStoreApplicationService
{
    Task<Result<ObjectStorePutResponse>> PutAsync(PutObjectStoreRequest request, CancellationToken cancellationToken);

    Task<Result<ObjectStoreGetResponse>> GetAsync(GetObjectStoreRequest request, CancellationToken cancellationToken);

    Task<Result<bool>> DeleteAsync(DeleteObjectStoreRequest request, CancellationToken cancellationToken);

    Task<Result<ObjectStorePresignResponse>> PresignGetAsync(
        PresignObjectStoreRequest request,
        CancellationToken cancellationToken);

    Task<Result<ObjectStorePresignResponse>> PresignPutAsync(
        PresignObjectStoreRequest request,
        CancellationToken cancellationToken);
}
