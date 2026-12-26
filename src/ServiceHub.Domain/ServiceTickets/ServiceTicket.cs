using System.Security.Cryptography;
using ServiceHub.Domain.Parts;
namespace ServiceHub.Domain.ServiceTickets;

public class ServiceTicket
{
    public Guid Id { get; private set; }
    public Guid DeviceId { get; private set; }
    public string ProblemDescription { get; private set; }
    public ServiceTicketStatus Status { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }
    public string TrackingCode { get; private set; }

    public ServiceTicket(Guid deviceId, string problemDescription)
    {
        if (deviceId == Guid.Empty)
        {
            throw new ArgumentException("Device id is required.", nameof(deviceId));
        }

        ArgumentException.ThrowIfNullOrWhiteSpace(problemDescription);

        Id = Guid.NewGuid();
        DeviceId = deviceId;
        ProblemDescription = problemDescription.Trim();
        Status = ServiceTicketStatus.Received;
        CreatedAtUtc = DateTime.UtcNow;
        TrackingCode = RandomNumberGenerator.GetString("ABCDEFGHJKLMNPQRSTUVWXYZ23456789", 10);
    }

    public void ChangeStatus(ServiceTicketStatus newStatus)
    {
        if (!CanChange(Status, newStatus))
        {
            throw new BusinessRuleException(
                $"Status cannot change from {Status} to {newStatus}.");
        }

        Status = newStatus;
    }

        public ServiceTicketPart UsePart(Part part, int quantity)
    {
        if (Status != ServiceTicketStatus.Repairing)
        {
            throw new BusinessRuleException(
                "Parts can only be used while the ticket is in Repairing status.");
        }

        part.DecreaseStock(quantity);

        return new ServiceTicketPart(Id, part.Id, quantity);
    }

    private static bool CanChange(ServiceTicketStatus current, ServiceTicketStatus next)
    {
        return (current, next) switch
        {
            (ServiceTicketStatus.Received, ServiceTicketStatus.Diagnosing) => true,
            (ServiceTicketStatus.Diagnosing, ServiceTicketStatus.WaitingApproval) => true,
            (ServiceTicketStatus.WaitingApproval, ServiceTicketStatus.Repairing) => true,
            (ServiceTicketStatus.WaitingApproval, ServiceTicketStatus.Cancelled) => true,
            (ServiceTicketStatus.Repairing, ServiceTicketStatus.Completed) => true,
            (ServiceTicketStatus.Completed, ServiceTicketStatus.Delivered) => true,
            _ => false
        };
    }
}