using System.Collections.Concurrent;
using Microsoft.Extensions.Options;

namespace DataManagement.Desktop.Services.Implementations;

public class CacheService : ICacheService
{
    private readonly ConcurrentDictionary<string, CacheItem> _cache = new();
    private readonly DataSettings _dataSettings;
    private readonly Timer _cleanupTimer;

    public CacheService(IOptions<DataSettings> dataSettings)
    {
        _dataSettings = dataSettings.Value;
        _cleanupTimer = new Timer(CleanupExpiredItems, null, TimeSpan.FromMinutes(5), TimeSpan.FromMinutes(5));
    }

    public T? Get<T>(string key)
    {
        if (_cache.TryGetValue(key, out var item) && !item.IsExpired)
        {
            return (T?)item.Value;
        }

        if (item?.IsExpired == true)
        {
            _cache.TryRemove(key, out _);
        }

        return default;
    }

    public void Set<T>(string key, T value, TimeSpan? expiration = null)
    {
        var expirationTime = expiration ?? TimeSpan.FromSeconds(_dataSettings.CacheTimeout);
        var item = new CacheItem
        {
            Value = value,
            ExpiresAt = DateTime.UtcNow.Add(expirationTime)
        };

        _cache.AddOrUpdate(key, item, (k, v) => item);
    }

    public void Remove(string key)
    {
        _cache.TryRemove(key, out _);
    }

    public void Clear()
    {
        _cache.Clear();
    }

    public bool Contains(string key)
    {
        return _cache.ContainsKey(key) && _cache[key].IsExpired == false;
    }

    private void CleanupExpiredItems(object? state)
    {
        var expiredKeys = _cache
            .Where(kvp => kvp.Value.IsExpired)
            .Select(kvp => kvp.Key)
            .ToList();

        foreach (var key in expiredKeys)
        {
            _cache.TryRemove(key, out _);
        }
    }

    private class CacheItem
    {
        public object? Value { get; set; }
        public DateTime ExpiresAt { get; set; }
        public bool IsExpired => DateTime.UtcNow > ExpiresAt;
    }
}