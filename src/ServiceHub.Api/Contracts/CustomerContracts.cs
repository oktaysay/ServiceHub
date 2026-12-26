using System.ComponentModel.DataAnnotations;

namespace ServiceHub.Api.Contracts;

public record CreateCustomerRequest(
    [Required] string FullName,
    [Required] string PhoneNumber);

public record UpdateCustomerRequest(
    [Required] string FullName,
    [Required] string PhoneNumber);

public record CustomerResponse(Guid Id, string FullName, string PhoneNumber);
