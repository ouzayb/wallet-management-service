using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging;
using StackExchange.Redis;
using System.Linq.Expressions;
using System.Security.Cryptography;
using wmm.Models;

namespace DataAccess.Repositories
{
    public class CachedRepository<T> : Repository<T> where T : class
    {
        protected readonly DbContext _context;
        protected readonly DbSet<T> _dbSet;
        protected readonly IDistributedCache _distributedCache;
        protected readonly IDatabase _redisDatabase;
        protected readonly ILogger _logger;

        public CachedRepository(DbContext context, IDistributedCache distributedCache, IConnectionMultiplexer mux, ILogger logger) : base(context)
        {
            _context = context;
            _dbSet = _context.Set<T>();
            _distributedCache = distributedCache;
            _redisDatabase = mux.GetDatabase();
            _logger = logger;

        }

        public async Task<T?> GetByIdAsync(Guid id)
        {
            // Check cache first
            var cacheKey = CacheKeys.DataKey<T>(id.ToString());
            var cachedEntity = await _distributedCache.GetStringAsync(cacheKey);

            if (!string.IsNullOrEmpty(cachedEntity))
            {
                return System.Text.Json.JsonSerializer.Deserialize<T?>(cachedEntity);
            }

            // If not in cache, retrieve from database
            var entity = await _dbSet.FindAsync(id);
            if (entity != null)
            {
                await CacheAndAddTag(id, entity); // Cache the entity with a default tag
            }

            return entity;
        }

        public virtual async Task UpdateAsync(T entity)
        {
            var key = GetPrimaryKeyString(entity);
            await InvalidateCacheAsync(key).ContinueWith(t =>
            {
                if (t.Exception != null)
                {
                    _logger.LogError(t.Exception, "Cache purge failed");
                    Console.WriteLine($"Cache purge failed for key: {key}");
                }
            });

            _dbSet.Update(entity);
        }

        public virtual async Task DeleteAsync(T entity)
        {
            var key = GetPrimaryKeyString(entity);
            _ = InvalidateCacheAsync(key).ContinueWith(t =>
            {
                if (t.Exception != null)
                    _logger.LogError(t.Exception, "Cache purge failed");
            });

            _dbSet.Remove(entity);
        }

        public void DeleteRange(IEnumerable<T> entities)
        {
            var keys = entities.Select(GetPrimaryKeyString).ToList();
            // Invalidate cache for each entity
            foreach (var key in keys)
            {
                _ = InvalidateCacheAsync(key).ContinueWith(t =>
                {
                    if (t.Exception != null)
                        _logger.LogError(t.Exception, "Cache purge failed");
                });
            }
            _dbSet.RemoveRange(entities);
        }

        protected async Task CacheAndAddTag(Guid id, T entity)
        {
            var id_str = id.ToString();
            await CacheAndAddTag(id_str, entity);

        }

        protected async virtual Task CacheAndAddTag(string id, T entity)
        {
            // Store in cache
            var cacheKey = CacheKeys.DataKey<T>(id);
            await CacheAsync(cacheKey, entity);

            // Create cache tag
            var tagKey = CacheKeys.TagKey<T>(id);
            await AddTagAsync(tagKey, cacheKey);

        }

        protected async Task AddTagAsync(string tagKey,string cacheKey)
        {
            await _redisDatabase.SetAddAsync(tagKey, cacheKey);
        }

        protected async Task CacheAsync(string cacheKey, T entity)
        {
            var serializedEntity = System.Text.Json.JsonSerializer.Serialize(entity);
            await CacheAsync(cacheKey, serializedEntity);
        }

        protected async Task CacheAsync(string cacheKey, string serializedEntity)
        {
            Console.WriteLine($"Caching {cacheKey}");
            await _distributedCache.SetStringAsync(cacheKey, serializedEntity);
        }

        protected async Task InvalidateCacheAsync(string id)
        {
            var tagKey = CacheKeys.TagKey<T>(id);

            await InvalidateCacheByTagAsync(tagKey);

        }

        protected async Task InvalidateCacheByTagAsync(string tagKey)
        {
            // read the members (RedisValue[])
            RedisValue[] members = await _redisDatabase.SetMembersAsync(tagKey);

            if (members == null || members.Length == 0)
                return; // nothing to delete

            // turn each RedisValue → string → RedisKey, and include the tag itself
            RedisKey[] keysToDelete = members
                .Select(v => (RedisKey)(string)v)  // RedisValue -> string -> RedisKey
            .Append((RedisKey)tagKey)          // also delete the tag set
                .ToArray();

            // bulk-delete in one round-trip
            if (keysToDelete.Length > 0)
                await _redisDatabase.KeyDeleteAsync(keysToDelete);

            Console.WriteLine($"Invalidated cache for tag: {tagKey} with keys: {string.Join(", ", keysToDelete)}");
        }

        private string GetPrimaryKeyString(T entity)
        {
            var entry = _context.Entry(entity);
            var keyProps = entry.Metadata.FindPrimaryKey()!.Properties;

            // Handle single- and multi-column keys
            var parts = keyProps
                .Select(p => entry.Property(p.Name).CurrentValue?.ToString() ?? "null");

            return string.Join(":", parts);          // e.g. "42" or "US:2025"
        }

    }

    static class CacheKeys
    {
        public static string DataKey<T>(string id) => $"Data:{typeof(T).Name}:{id}"; // e.g. "Data:User:7"
        public static string TagKey<T>(string id) => $"tag:{typeof(T).Name}:{id}";  // e.g. "tag:User:7"
        public static string OwnerKey<T>(string id) => $"owner:{typeof(T).Name}:{id}"; // e.g. "owner:Wallet:7"
        public static string OwnerTagKey<T>(string id) => $"ownerTag:{typeof(T).Name}:{id}"; // e.g. "ownerTag:Wallet:7"
    }

}
