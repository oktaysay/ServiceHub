using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ServiceHub.Domain.ServiceTickets;
using ServiceHub.Infrastructure.Persistence;

namespace ServiceHub.Api.Controllers;

public record TrackingResponse(
    string Device, ServiceTicketStatus Status, DateTime CreatedAtUtc);

[AllowAnonymous]
[ApiController]
[Route("api/tracking")]
public class TrackingController : ControllerBase
{
    private readonly ServiceHubDbContext _dbContext;

    public TrackingController(ServiceHubDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    [HttpGet("{code}")]
    public async Task<ActionResult<TrackingResponse>> Get(
        string code, CancellationToken cancellationToken)
    {
        var normalizedCode = code.Trim().ToUpperInvariant();

        var result = await (
            from ticket in _dbContext.ServiceTickets
            join device in _dbContext.Devices on ticket.DeviceId equals device.Id
            where ticket.TrackingCode == normalizedCode
            select new TrackingResponse(
                device.Brand + " " + device.Model,
                ticket.Status,
                ticket.CreatedAtUtc))
            .FirstOrDefaultAsync(cancellationToken);

        return result is null
            ? Problem(
                statusCode: StatusCodes.Status404NotFound,
                detail: "No service record was found for this code.")
            : Ok(result);
    }
}
