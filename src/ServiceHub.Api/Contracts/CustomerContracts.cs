namespace ServiceHub.Api.Contracts;

public record CreateCustomerRequest(string FullName, string PhoneNumber);

public record CustomerResponse(Guid Id, string FullName, string PhoneNumber);