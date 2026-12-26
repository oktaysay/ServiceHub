using ServiceHub.Domain.ErpTransfers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ServiceHub.Api.Contracts;
using ServiceHub.Api.Services;
using ServiceHub.Domain.ServiceTickets;
using ServiceHub.Infrastructure.Persistence;

namespace ServiceHub.Api.Controllers;

[ApiController]
[Route("api/service-tickets")]
public class ServiceTicketsController : ControllerBase
{
    private readonly ServiceHubDbContext _dbContext;

    public ServiceTicketsController(ServiceHubDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    [HttpPost]
    public async Task<ActionResult<ServiceTicketResponse>> Create(
        CreateServiceTicketRequest request,
        CancellationToken cancellationToken)
    {
        var deviceExists = await _dbContext.Devices
            .AnyAsync(d => d.Id == request.DeviceId, cancellationToken);

        if (!deviceExists)
        {
            return NotFoundProblem("Device was not found.");
        }

        var ticket = new ServiceTicket(request.DeviceId, request.ProblemDescription);

        _dbContext.ServiceTickets.Add(ticket);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return CreatedAtAction(
            nameof(GetById), new { id = ticket.Id }, ToResponse(ticket));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ServiceTicketResponse>> GetById(
        Guid id,
        CancellationToken cancellationToken)
    {
        var ticket = await _dbContext.ServiceTickets
            .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);

        return ticket is null
            ? NotFoundProblem("Service ticket was not found.")
            : Ok(ToResponse(ticket));
    }

    [HttpPatch("{id:guid}/status")]
    public async Task<ActionResult<ServiceTicketResponse>> ChangeStatus(
        Guid id,
        ChangeStatusRequest request,
        CancellationToken cancellationToken)
    {
        var ticket = await _dbContext.ServiceTickets
            .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);

        if (ticket is null)
        {
            return NotFoundProblem("Service ticket was not found.");
        }

        ticket.ChangeStatus(request.Status);

        if (ticket.Status == ServiceTicketStatus.Completed)
        {
            _dbContext.ErpTransfers.Add(new ErpTransfer(ticket.Id));
        }

        await _dbContext.SaveChangesAsync(cancellationToken);

        return Ok(ToResponse(ticket));
    }

    [HttpPost("{id:guid}/parts")]
    public async Task<ActionResult<ServiceTicketPartResponse>> UsePart(
        Guid id,
        UsePartRequest request,
        [FromServices] PartListCache partListCache,
        CancellationToken cancellationToken)
    {
        var ticket = await _dbContext.ServiceTickets
            .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);

        if (ticket is null)
        {
            return NotFoundProblem("Service ticket was not found.");
        }

        var part = await _dbContext.Parts
            .FirstOrDefaultAsync(p => p.Id == request.PartId, cancellationToken);

        if (part is null)
        {
            return NotFoundProblem("Part was not found.");
        }

        var usedPart = ticket.UsePart(part, request.Quantity);

        _dbContext.ServiceTicketParts.Add(usedPart);
        await _dbContext.SaveChangesAsync(cancellationToken);
        await partListCache.RemoveAsync(cancellationToken);

        return StatusCode(
            StatusCodes.Status201Created,
            new ServiceTicketPartResponse(
                usedPart.Id,
                usedPart.ServiceTicketId,
                usedPart.PartId,
                usedPart.Quantity,
                usedPart.UsedAtUtc));
    }

    private ObjectResult NotFoundProblem(string detail)
    {
        return Problem(statusCode: StatusCodes.Status404NotFound, detail: detail);
    }

    private static ServiceTicketResponse ToResponse(ServiceTicket ticket)
    {
        return new ServiceTicketResponse(
            ticket.Id,
            ticket.DeviceId,
            ticket.ProblemDescription,
            ticket.Status,
            ticket.CreatedAtUtc,
            ticket.TrackingCode);
    }
}
