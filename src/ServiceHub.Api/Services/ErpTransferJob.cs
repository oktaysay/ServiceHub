using Hangfire;
using ServiceHub.Infrastructure.Erp;

namespace ServiceHub.Api.Services;

public class ErpTransferJob
{
    private readonly ErpTransferSender _sender;

    public ErpTransferJob(ErpTransferSender sender)
    {
        _sender = sender;
    }

    [DisableConcurrentExecution(timeoutInSeconds: 10)]
    [AutomaticRetry(Attempts = 0)]
    public Task RunAsync(CancellationToken cancellationToken)
    {
        return _sender.SendPendingAsync(cancellationToken);
    }
}
