using Microsoft.AspNetCore.Mvc;
using ServiceHub.Infrastructure.Erp;

namespace ServiceHub.Api.Controllers;

public record ErpMaterialResponse(string MaterialCode, int Quantity);

[ApiController]
[Route("api/erp-materials")]
public class ErpMaterialsController : ControllerBase
{
    private readonly ErpSoapClient _erpSoapClient;

    public ErpMaterialsController(ErpSoapClient erpSoapClient)
    {
        _erpSoapClient = erpSoapClient;
    }

    [HttpGet("{code}")]
    public async Task<ActionResult<ErpMaterialResponse>> GetStock(
        string code, CancellationToken cancellationToken)
    {
        var quantity = await _erpSoapClient.GetMaterialStockAsync(code, cancellationToken);

        return quantity is null
            ? Problem(
                statusCode: StatusCodes.Status404NotFound,
                detail: "Material was not found in ERP.")
            : Ok(new ErpMaterialResponse(code, quantity.Value));
    }
}
