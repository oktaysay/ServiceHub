namespace ServiceHub.Domain.ServiceTickets;

public class ServiceTicketPart
{
    public Guid Id { get; private set; }
    public Guid ServiceTicketId { get; private set; }
    public Guid PartId { get; private set; }
    public int Quantity { get; private set; }
    public DateTime UsedAtUtc { get; private set; }

    public ServiceTicketPart(Guid serviceTicketId, Guid partId, int quantity)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(quantity);

        Id = Guid.NewGuid();
        ServiceTicketId = serviceTicketId;
        PartId = partId;
        Quantity = quantity;
        UsedAtUtc = DateTime.UtcNow;
    }
}