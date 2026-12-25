using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ServiceHub.Api.Contracts;
using ServiceHub.Domain.Devices;
using ServiceHub.Infrastructure.Persistence;

namespace ServiceHub.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DevicesController : ControllerBase
{
    private readonly ServiceHubDbContext _dbContext;

    public DevicesController(ServiceHubDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    [HttpPost]
    public async Task<ActionResult<DeviceResponse>> Create(
        CreateDeviceRequest request,
        CancellationToken cancellationToken)
    {
        var customerExists = await _dbContext.Customers
            .AnyAsync(c => c.Id == request.CustomerId, cancellationToken);

        if (!customerExists)
        {
            return Problem(
                statusCode: StatusCodes.Status404NotFound,
                detail: "Customer was not found.");
        }

        var device = new Device(
            request.CustomerId, request.Brand, request.Model, request.SerialNumber);

        _dbContext.Devices.Add(device);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return CreatedAtAction(
            nameof(GetById), new { id = device.Id }, ToResponse(device));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<DeviceResponse>> GetById(
        Guid id,
        CancellationToken cancellationToken)
    {
        var device = await _dbContext.Devices
            .FirstOrDefaultAsync(d => d.Id == id, cancellationToken);

        return device is null ? NotFound() : Ok(ToResponse(device));
    }

    private static DeviceResponse ToResponse(Device device)
    {
        return new DeviceResponse(
            device.Id, device.CustomerId, device.Brand, device.Model, device.SerialNumber);
    }
}