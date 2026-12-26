using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ServiceHub.Domain.ErpTransfers;
using ServiceHub.Infrastructure.Persistence;

namespace ServiceHub.Infrastructure.Erp;

public class ErpTransferSender
{
    private readonly ServiceHubDbContext _dbContext;
    private readonly ErpClient _erpClient;
    private readonly ILogger<ErpTransferSender> _logger;

    public ErpTransferSender(
        ServiceHubDbContext dbContext,
        ErpClient erpClient,
        ILogger<ErpTransferSender> logger)
    {
        _dbContext = dbContext;
        _erpClient = erpClient;
        _logger = logger;
    }

    public async Task SendPendingAsync(CancellationToken cancellationToken)
    {
        var items = await _dbContext.ErpTransfers
            .Where(transfer => transfer.Status == ErpTransferStatus.Pending)
            .OrderBy(transfer => transfer.CreatedAtUtc)
            .Take(20)
            .Join(
                _dbContext.ServiceTickets,
                transfer => transfer.ServiceTicketId,
                ticket => ticket.Id,
                (transfer, ticket) => new { Transfer = transfer, ticket.ProblemDescription })
            .ToListAsync(cancellationToken);

        foreach (var item in items)
        {
            try
            {
                var documentNumber = await _erpClient.SendServiceOrderAsync(
                    item.Transfer.Id,
                    item.Transfer.ServiceTicketId,
                    item.ProblemDescription,
                    cancellationToken);

                item.Transfer.MarkSent(documentNumber);
            }
            catch (Exception exception) when (!cancellationToken.IsCancellationRequested)
            {
                _logger.LogWarning(
                    exception, "ERP transfer {TransferId} failed", item.Transfer.Id);
                item.Transfer.MarkFailed(exception.Message);
            }

            await _dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
