using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OmidBank.Common.Models.Read.Results;

namespace OmidBank.Acl.ObjectStore.Endpoints.WebApi.Controllers;

public static class ObjectStoreActionResult
{
    public static IActionResult From<T>(Result<T> result)
    {
        if (result.IsSuccess)
            return new OkObjectResult(result);

        var status = result.Error?.Category switch
        {
            EErrorCategory.NotFound => StatusCodes.Status404NotFound,
            EErrorCategory.Unauthorized => StatusCodes.Status401Unauthorized,
            EErrorCategory.Validation or EErrorCategory.Business => StatusCodes.Status400BadRequest,
            EErrorCategory.ExternalService => StatusCodes.Status502BadGateway,
            _ => StatusCodes.Status500InternalServerError
        };

        return new ObjectResult(result) { StatusCode = status };
    }
}
