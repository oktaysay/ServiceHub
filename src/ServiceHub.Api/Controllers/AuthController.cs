using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ServiceHub.Api.Contracts;
using ServiceHub.Api.Services;
using ServiceHub.Infrastructure.Identity;
using ServiceHub.Infrastructure.Persistence;

namespace ServiceHub.Api.Controllers;

[AllowAnonymous]
[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly UserManager<AppUser> _userManager;
    private readonly JwtTokenService _tokenService;
    private readonly ServiceHubDbContext _dbContext;

    public AuthController(
        UserManager<AppUser> userManager,
        JwtTokenService tokenService,
        ServiceHubDbContext dbContext)
    {
        _userManager = userManager;
        _tokenService = tokenService;
        _dbContext = dbContext;
    }

    [HttpPost("register")]
    public async Task<ActionResult<RegisterResponse>> Register(RegisterRequest request)
    {
        var user = new AppUser
        {
            UserName = request.Email,
            Email = request.Email
        };

        var result = await _userManager.CreateAsync(user, request.Password);

        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(error.Code, error.Description);
            }

            return ValidationProblem(ModelState);
        }

        return StatusCode(
            StatusCodes.Status201Created,
            new RegisterResponse(user.Id, request.Email));
    }

    [HttpPost("login")]
    public async Task<ActionResult<LoginResponse>> Login(
        LoginRequest request,
        CancellationToken cancellationToken)
    {
        var user = await _userManager.FindByEmailAsync(request.Email);

        if (user is null ||
            !await _userManager.CheckPasswordAsync(user, request.Password))
        {
            return Unauthenticated("Email or password is incorrect.");
        }

        return Ok(await IssueTokensAsync(user, cancellationToken));
    }

    [HttpPost("refresh")]
    public async Task<ActionResult<LoginResponse>> Refresh(
        RefreshRequest request,
        CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;
        var hash = Hash(request.RefreshToken);

        var storedToken = await _dbContext.RefreshTokens
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.TokenHash == hash, cancellationToken);

        if (storedToken is null || storedToken.ExpiresAtUtc <= now)
        {
            return Unauthenticated("Refresh token is invalid.");
        }

        var revokedCount = await _dbContext.RefreshTokens
            .Where(t => t.Id == storedToken.Id && t.RevokedAtUtc == null)
            .ExecuteUpdateAsync(
                setters => setters.SetProperty(t => t.RevokedAtUtc, (DateTime?)now),
                cancellationToken);

        if (revokedCount == 0)
        {
            await _dbContext.RefreshTokens
                .Where(t => t.UserId == storedToken.UserId && t.RevokedAtUtc == null)
                .ExecuteUpdateAsync(
                    setters => setters.SetProperty(t => t.RevokedAtUtc, (DateTime?)now),
                    cancellationToken);

            return Unauthenticated("Refresh token is invalid.");
        }

        var user = await _userManager.FindByIdAsync(storedToken.UserId.ToString());

        if (user is null)
        {
            return Unauthenticated("Refresh token is invalid.");
        }

        return Ok(await IssueTokensAsync(user, cancellationToken));
    }

    private async Task<LoginResponse> IssueTokensAsync(
        AppUser user,
        CancellationToken cancellationToken)
    {
        var roles = await _userManager.GetRolesAsync(user);
        var accessToken = _tokenService.CreateToken(user, roles);
        var refreshToken = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));

        _dbContext.RefreshTokens.Add(new RefreshToken(
            user.Id, Hash(refreshToken), DateTime.UtcNow.AddDays(7)));
        await _dbContext.SaveChangesAsync(cancellationToken);

        return new LoginResponse(accessToken, refreshToken);
    }

    private ObjectResult Unauthenticated(string detail)
    {
        return Problem(
            statusCode: StatusCodes.Status401Unauthorized,
            detail: detail);
    }

    private static string Hash(string value)
    {
        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(value)));
    }
}
