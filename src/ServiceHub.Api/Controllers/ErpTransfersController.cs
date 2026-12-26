using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ServiceHub.Domain.ErpTransfers;
using ServiceHub.Infrastructure.Erp;
using ServiceHub.Infrastructure.Persistence;

namespace ServiceHub.Api.Controllers;

public record ErpTransferResponse(
    Guid ServiceTicketId,
    ErpTransferStatus Status,
    int AttemptCount,
    string? DocumentNumber,
    string? LastError);

[Authorize(Roles = "Admin")]
[ApiController]
[Route("api/erp-transfers")]
public class ErpTransfersController : ControllerBase
{
    private readonly ServiceHubDbContext _dbContext;
    private readonly ErpTransferSender _sender;

    public ErpTransfersController(ServiceHubDbContext dbContext, ErpTransferSender sender)
    {
        _dbContext = dbContext;
        _sender = sender;
    }

    [HttpPost("send")]
    public async Task<ActionResult<List<ErpTransferResponse>>> Send(
        CancellationToken cancellationToken)
    {
        await _sender.SendPendingAsync(cancellationToken);

        return await GetAll(cancellationToken);
    }

    [HttpGet]
    public async Task<ActionResult<List<ErpTransferResponse>>> GetAll(
        CancellationToken cancellationToken)
    {
        return Ok(await _dbContext.ErpTransfers
            .AsNoTracking()
            .OrderByDescending(transfer => transfer.CreatedAtUtc)
            .Take(50)
            .Select(transfer => new ErpTransferResponse(
                transfer.ServiceTicketId,
                transfer.Status,
                transfer.AttemptCount,
                transfer.DocumentNumber,
                transfer.LastError))
            .ToListAsync(cancellationToken));
    }
}
