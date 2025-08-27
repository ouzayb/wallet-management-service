
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging;
using StackExchange.Redis;
using wmm.DataAccess.Data;

namespace DataAccess.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly DataContext _db;
        private readonly IDistributedCache _distributedCache;
        private readonly IConnectionMultiplexer _mux;
        private readonly ILogger<UnitOfWork> _logger;

        // enginar
        public IAddressRepository Addresses { get; }
        public IWalletRepository Wallets { get; }

        public UnitOfWork(DataContext db, IDistributedCache distributedCache, IConnectionMultiplexer mux, ILogger<UnitOfWork> logger)
        {
            _db = db;
            _distributedCache = distributedCache;
            _mux = mux;
            _logger = logger;

            Addresses = new AddressRepository(_db);
            Wallets = new WalletRepository(_db, _distributedCache, _mux, _logger);


        }

        public async Task<int> CommitAsync()
        {
            return await _db.SaveChangesAsync();
        }

        public void Dispose()
        {
            _db.Dispose();
        }
    }
}
