
using wmm.DataAccess.Data;
using wmm.Models;

namespace DataAccess.Repositories
{
    public class AddressRepository : Repository<Address>, IAddressRepository
    {
        private readonly DataContext _db;
        public AddressRepository(DataContext db) : base(db)
        {
            _db = db;
        }
    }
}
