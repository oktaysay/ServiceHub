using Microsoft.AspNetCore.Mvc;

namespace ServiceHub.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class InfoController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
       return Ok(new { application = "ServiceHub" });
    }
}