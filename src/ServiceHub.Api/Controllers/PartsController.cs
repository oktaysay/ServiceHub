using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ServiceHub.Api.Contracts;
using ServiceHub.Api.Services;
using ServiceHub.Domain.Parts;
using ServiceHub.Infrastructure.Persistence;

namespace ServiceHub.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PartsController : ControllerBase
{
    private readonly ServiceHubDbContext _dbContext;
    private readonly PartListCache _partListCache;

    public PartsController(ServiceHubDbContext dbContext, PartListCache partListCache)
    {
        _dbContext = dbContext;
        _partListCache = partListCache;
    }

    [HttpGet]
    public async Task<ActionResult<List<PartResponse>>> GetAll(
        CancellationToken cancellationToken)
    {
        var cachedParts = await _partListCache.GetAsync(cancellationToken);

        if (cachedParts is not null)
        {
            return Ok(cachedParts);
        }

        var parts = await _dbContext.Parts
            .OrderBy(p => p.Name)
            .Select(p => new PartResponse(p.Id, p.Name, p.StockQuantity))
            .ToListAsync(cancellationToken);

        await _partListCache.SetAsync(parts, cancellationToken);

        return Ok(parts);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<ActionResult<PartResponse>> Create(
        CreatePartRequest request,
        CancellationToken cancellationToken)
    {
        var part = new Part(request.Name, request.StockQuantity);

        _dbContext.Parts.Add(part);
        await _dbContext.SaveChangesAsync(cancellationToken);
        await _partListCache.RemoveAsync(cancellationToken);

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
