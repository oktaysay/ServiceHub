using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ServiceHub.Api.Contracts;
using ServiceHub.Domain.Parts;
using ServiceHub.Infrastructure.Persistence;

namespace ServiceHub.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PartsController : ControllerBase
{
    private readonly ServiceHubDbContext _dbContext;

    public PartsController(ServiceHubDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    [Microsoft.AspNetCore.Authorization.Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<ActionResult<PartResponse>> Create(
        CreatePartRequest request,
        CancellationToken cancellationToken)
    {
        var part = new Part(request.Name, request.StockQuantity);

        _dbContext.Parts.Add(part);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return CreatedAtAction(
            nameof(GetById), new { id = part.Id }, ToResponse(part));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<PartResponse>> GetById(
        Guid id,
        CancellationToken cancellationToken)
    {
        var part = await _dbContext.Parts
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

        return part is null ? NotFound() : Ok(ToResponse(part));
    }

    private static PartResponse ToResponse(Part part)
    {
        return new PartResponse(part.Id, part.Name, part.StockQuantity);
    }
}