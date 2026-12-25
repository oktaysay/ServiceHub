using System.ComponentModel.DataAnnotations;
using ServiceHub.Domain.ServiceTickets;

namespace ServiceHub.Api.Contracts;

public record CreateServiceTicketRequest(
    Guid DeviceId,
    [Required] string ProblemDescription);

public record ChangeStatusRequest(ServiceTicketStatus Status);

public record ServiceTicketResponse(
    Guid Id,
    Guid DeviceId,
    string ProblemDescription,
    ServiceTicketStatus Status,
    DateTime CreatedAtUtc);