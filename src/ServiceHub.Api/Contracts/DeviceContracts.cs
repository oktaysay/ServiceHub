using System.ComponentModel.DataAnnotations;

namespace ServiceHub.Api.Contracts;

public record CreateDeviceRequest(
    Guid CustomerId,
    [Required] string Brand,
    [Required] string Model,
    [Required] string SerialNumber);

public record DeviceResponse(
    Guid Id, Guid CustomerId, string Brand, string Model, string SerialNumber);