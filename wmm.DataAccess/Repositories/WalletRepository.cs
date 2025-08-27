using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging;
using StackExchange.Redis;
using wmm.DataAccess.Data;
using wmm.Models;

namespace DataAccess.Repositories
{
    public class WalletRepository : CachedRepository<Wallet>, IWalletRepository
    {
        private readonly DataContext _db;
        public WalletRepository(DataContext db, IDistributedCache distributedCache, IConnectionMultiplexer mux, ILogger logger) : base(db, distributedCache, mux, logger)
        {
            _db = db;
        }

        public override Task AddAsync(Wallet entity)
        {
            _ = InvalidateOwnerCacheAsync(entity.UserId.ToString());
            return base.AddAsync(entity);
        }

        public async Task<IEnumerable<Wallet?>> GetByOwnerAsync(Guid id)
        {
            var cacheKey = CacheKeys.OwnerKey<Wallet>(id.ToString());
            var cachedEntity = await _distributedCache.GetStringAsync(cacheKey);

            if (!string.IsNullOrEmpty(cachedEntity))
            {
                return System.Text.Json.JsonSerializer.Deserialize<IEnumerable<Wallet?>>(cachedEntity);
            }

            // If not in cache, retrieve from database
            var entity = await GetAsync(w => w.UserId == id);
            if (entity != null)
            {
                var serializedEntity = System.Text.Json.JsonSerializer.Serialize(entity);
                await _distributedCache.SetStringAsync(cacheKey, serializedEntity);

                var tagKey = CacheKeys.OwnerTagKey<Wallet>(id.ToString());
                await AddTagAsync(tagKey, cacheKey);
            }

            return entity;
        }



        /*protected async override Task CacheAndAddTag(string id, Wallet entity)
        {
            // Invalidate owner cache tag
            var ownerTagKey = CacheKeys.OwnerTagKey<Wallet>(entity.UserId.ToString());
            InvalidateCacheByTagAsync(ownerTagKey);

            base.CacheAndAddTag(id, entity);

        }*/

        public override async Task UpdateAsync(Wallet entity)
        {
            await base.UpdateAsync(entity);
            await InvalidateOwnerCacheAsync(entity.UserId.ToString());
        }

        public override async Task DeleteAsync(Wallet entity)
        {
            await base.DeleteAsync(entity);
            await InvalidateOwnerCacheAsync(entity.UserId.ToString());
        }

        protected async Task InvalidateOwnerCacheAsync(string id)
        {
            var tagKey = CacheKeys.OwnerTagKey<Wallet>(id);

            await InvalidateCacheByTagAsync(tagKey);

        }
    }
}
