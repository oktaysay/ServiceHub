namespace ServiceHub.Domain.ErpTransfers;

public enum ErpTransferStatus
{
    Pending = 1,
    Sent = 2
}

public class ErpTransfer
{
    public Guid Id { get; private set; }
    public Guid ServiceTicketId { get; private set; }
    public ErpTransferStatus Status { get; private set; }
    public int AttemptCount { get; private set; }
    public string? DocumentNumber { get; private set; }
    public string? LastError { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }
    public DateTime? SentAtUtc { get; private set; }

    public ErpTransfer(Guid serviceTicketId)
    {
        Id = Guid.NewGuid();
        ServiceTicketId = serviceTicketId;
        Status = ErpTransferStatus.Pending;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public void MarkSent(string documentNumber)
    {
        AttemptCount++;
        Status = ErpTransferStatus.Sent;
        DocumentNumber = documentNumber;
        LastError = null;
        SentAtUtc = DateTime.UtcNow;
    }

    public void MarkFailed(string error)
    {
        AttemptCount++;
        LastError = error;
    }
}
