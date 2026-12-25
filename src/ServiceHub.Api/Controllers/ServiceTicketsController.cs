using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ServiceHub.Api.Contracts;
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
            return Problem(
                statusCode: StatusCodes.Status404NotFound,
                detail: "Device was not found.");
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

        return ticket is null ? NotFound() : Ok(ToResponse(ticket));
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
            return NotFound();
        }

        try
        {
            ticket.ChangeStatus(request.Status);
        }
        catch (InvalidOperationException exception)
        {
            return Problem(
                statusCode: StatusCodes.Status409Conflict,
                detail: exception.Message);
        }

        await _dbContext.SaveChangesAsync(cancellationToken);

        return Ok(ToResponse(ticket));
    }

        [HttpPost("{id:guid}/parts")]
    public async Task<ActionResult<ServiceTicketPartResponse>> UsePart(
        Guid id,
        UsePartRequest request,
        CancellationToken cancellationToken)
    {
        var ticket = await _dbContext.ServiceTickets
            .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);

        if (ticket is null)
        {
            return Problem(
                statusCode: StatusCodes.Status404NotFound,
                detail: "Service ticket was not found.");
        }

        var part = await _dbContext.Parts
            .FirstOrDefaultAsync(p => p.Id == request.PartId, cancellationToken);

        if (part is null)
        {
            return Problem(
                statusCode: StatusCodes.Status404NotFound,
                detail: "Part was not found.");
        }

        ServiceTicketPart usedPart;

        try
        {
            usedPart = ticket.UsePart(part, request.Quantity);
        }
        catch (InvalidOperationException exception)
        {
            return Problem(
                statusCode: StatusCodes.Status409Conflict,
                detail: exception.Message);
        }
        _dbContext.ServiceTicketParts.Add(usedPart);

        try
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            return Problem(
                statusCode: StatusCodes.Status409Conflict,
                detail: "Stock was changed by another user. Please try again.");
        }

        return StatusCode(
            StatusCodes.Status201Created,
            new ServiceTicketPartResponse(
                usedPart.Id,
                usedPart.ServiceTicketId,
                usedPart.PartId,
                usedPart.Quantity,
                usedPart.UsedAtUtc));
    }

    private static ServiceTicketResponse ToResponse(ServiceTicket ticket)
    {
        return new ServiceTicketResponse(
            ticket.Id,
            ticket.DeviceId,
            ticket.ProblemDescription,
            ticket.Status,
            ticket.CreatedAtUtc);
    }
}