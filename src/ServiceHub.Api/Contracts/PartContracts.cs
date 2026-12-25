using System.ComponentModel.DataAnnotations;

namespace ServiceHub.Api.Contracts;

public record CreatePartRequest(
    [Required] string Name,
    [Range(0, int.MaxValue)] int StockQuantity);

public record PartResponse(Guid Id, string Name, int StockQuantity);