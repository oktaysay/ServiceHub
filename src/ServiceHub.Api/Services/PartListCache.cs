using System.Text.Json;
using Microsoft.Extensions.Caching.Distributed;
using ServiceHub.Api.Contracts;

namespace ServiceHub.Api.Services;

public class PartListCache
{
    private const string Key = "parts:all";
    private static readonly TimeSpan OperationTimeout = TimeSpan.FromMilliseconds(500);
    private static readonly TimeSpan PauseAfterFailure = TimeSpan.FromSeconds(30);

    private readonly IDistributedCache _cache;
    private readonly ILogger<PartListCache> _logger;
    private long _pausedUntilTicks;

    public PartListCache(IDistributedCache cache, ILogger<PartListCache> logger)
    {
        _cache = cache;
        _logger = logger;
    }

    public async Task<List<PartResponse>?> GetAsync(CancellationToken cancellationToken)
    {
        string? json = null;

        await RunAsync(
            async () => json = await _cache.GetStringAsync(Key, cancellationToken),
            cancellationToken);

        return json is null
            ? null
            : JsonSerializer.Deserialize<List<PartResponse>>(json);
    }

    public Task SetAsync(List<PartResponse> parts, CancellationToken cancellationToken)
    {
        var options = new DistributedCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(1)
        };

        return RunAsync(
            () => _cache.SetStringAsync(
                Key, JsonSerializer.Serialize(parts), options, cancellationToken),
            cancellationToken);
    }

    public Task RemoveAsync(CancellationToken cancellationToken)
    {
        return RunAsync(() => _cache.RemoveAsync(Key, cancellationToken), cancellationToken);
    }

    private async Task RunAsync(Func<Task> operation, CancellationToken cancellationToken)
    {
        if (DateTime.UtcNow.Ticks < Interlocked.Read(ref _pausedUntilTicks))
        {
            return;
        }

        try
        {
            await operation().WaitAsync(OperationTimeout, cancellationToken);
        }
        catch (Exception exception) when (!cancellationToken.IsCancellationRequested)
        {
            Interlocked.Exchange(
                ref _pausedUntilTicks, DateTime.UtcNow.Add(PauseAfterFailure).Ticks);
            _logger.LogWarning(exception, "Cache is not available, pausing it");
        }
    }
}
