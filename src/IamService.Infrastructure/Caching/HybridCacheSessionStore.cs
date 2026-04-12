using Microsoft.Extensions.Caching.Hybrid;

namespace IamService.Infrastructure.Caching;

public sealed class HybridCacheSessionStore
{
    private static readonly TimeSpan DefaultTtl = TimeSpan.FromMinutes(30);

    private readonly HybridCache _cache;

    public HybridCacheSessionStore(HybridCache cache)
    {
        _cache = cache;
    }

    public async Task<T?> GetAsync<T>(string key, CancellationToken cancellationToken = default)
        where T : class
    {
        return await _cache.GetOrCreateAsync(
            key,
            _ => ValueTask.FromResult<T?>(null),
            cancellationToken: cancellationToken);
    }

    public async Task SetAsync<T>(
        string key,
        T value,
        TimeSpan? ttl = null,
        CancellationToken cancellationToken = default)
        where T : class
    {
        var options = new HybridCacheEntryOptions
        {
            Expiration = ttl ?? DefaultTtl
        };

        await _cache.SetAsync(key, value, options, cancellationToken: cancellationToken);
    }

    public async Task RemoveAsync(string key, CancellationToken cancellationToken = default)
    {
        await _cache.RemoveAsync(key, cancellationToken);
    }

    public static string SessionKey(Guid sessionId) => $"session:{sessionId}";
}
