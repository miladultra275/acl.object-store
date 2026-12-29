using Microsoft.AspNetCore.Mvc;
using OmidBank.Acl.ObjectStore.Core.ApplicationService;
using OmidBank.Services.ObjectStore.Request;

namespace OmidBank.Acl.ObjectStore.Endpoints.WebApi.Controllers;

[ApiController]
[Route("v1/objects")]
public sealed class ObjectsController(IObjectStoreApplicationService service) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Put([FromBody] PutObjectStoreRequest request, CancellationToken cancellationToken)
    {
        var response = await service.PutAsync(request, cancellationToken);
        return ObjectStoreActionResult.From(response);
    }

    [HttpPost("get")]
    public async Task<IActionResult> Get([FromBody] GetObjectStoreRequest request, CancellationToken cancellationToken)
    {
        var response = await service.GetAsync(request, cancellationToken);
        return ObjectStoreActionResult.From(response);
    }

    [HttpPost("delete")]
    public async Task<IActionResult> Delete(
        [FromBody] DeleteObjectStoreRequest request,
        CancellationToken cancellationToken)
    {
        var response = await service.DeleteAsync(request, cancellationToken);
        return ObjectStoreActionResult.From(response);
    }

    [HttpPost("presign/get")]
    public async Task<IActionResult> PresignGet(
        [FromBody] PresignObjectStoreRequest request,
        CancellationToken cancellationToken)
    {
        var response = await service.PresignGetAsync(request, cancellationToken);
        return ObjectStoreActionResult.From(response);
    }

    [HttpPost("presign/put")]
    public async Task<IActionResult> PresignPut(
        [FromBody] PresignObjectStoreRequest request,
        CancellationToken cancellationToken)
    {
        var response = await service.PresignPutAsync(request, cancellationToken);
        return ObjectStoreActionResult.From(response);
    }
}
