using System.ComponentModel.DataAnnotations;

namespace ServiceHub.Api.Contracts;

public record RegisterRequest(
    [Required, EmailAddress] string Email,
    [Required] string Password);

public record RegisterResponse(Guid Id, string Email);

public record LoginRequest(
    [Required] string Email,
    [Required] string Password);

public record LoginResponse(string AccessToken, string RefreshToken);

public record RefreshRequest([Required] string RefreshToken);
