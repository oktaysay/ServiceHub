namespace ServiceHub.Domain.ServiceTickets;

public enum ServiceTicketStatus
{
    Received = 1,
    Diagnosing = 2,
    WaitingApproval = 3,
    Repairing = 4,
    Completed = 5,
    Delivered = 6,
    Cancelled = 7
}