using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ServiceHub.Domain.ServiceTickets;
using ServiceHub.Infrastructure.Persistence;

namespace ServiceHub.Api.Controllers;

public record TicketReportRow(
    Guid TicketId,
    string CustomerName,
    string Device,
    ServiceTicketStatus Status,
    DateTime CreatedAtUtc);

public record TicketReport(
    int TotalCount, int Page, int PageSize, List<TicketReportRow> Items);

[ApiController]
[Route("api/reports")]
public class ReportsController : ControllerBase
{
    private readonly ServiceHubDbContext _dbContext;

    public ReportsController(ServiceHubDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    [HttpGet("tickets")]
    public async Task<ActionResult<TicketReport>> GetTickets(
        CancellationToken cancellationToken,
        [FromQuery] ServiceTicketStatus? status = null,
        [FromQuery, Range(1, 10000)] int page = 1,
        [FromQuery, Range(1, 100)] int pageSize = 20)
    {
        var tickets = _dbContext.ServiceTickets.AsNoTracking();

        if (status is not null)
        {
            tickets = tickets.Where(t => t.Status == status);
        }

        var totalCount = await tickets.CountAsync(cancellationToken);

        var items = await (
            from ticket in tickets
            join device in _dbContext.Devices on ticket.DeviceId equals device.Id
            join customer in _dbContext.Customers on device.CustomerId equals customer.Id
            orderby ticket.CreatedAtUtc descending, ticket.Id
            select new TicketReportRow(
                ticket.Id,
                customer.FullName,
                device.Brand + " " + device.Model,
                ticket.Status,
                ticket.CreatedAtUtc))
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return Ok(new TicketReport(totalCount, page, pageSize, items));
    }
}
