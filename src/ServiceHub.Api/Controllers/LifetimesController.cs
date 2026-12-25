using Microsoft.AspNetCore.Mvc;
using ServiceHub.Api.Services;

namespace ServiceHub.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LifetimesController : ControllerBase
{
    private readonly InstanceTracker _first;
    private readonly InstanceTracker _second;

    public LifetimesController(InstanceTracker first, InstanceTracker second)
    {
        _first = first;
        _second = second;
    }

    [HttpGet]
    public IActionResult Get()
    {
        return Ok(new { first = _first.Id, second = _second.Id });
    }
}