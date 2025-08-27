using System.Linq.Expressions;
using wmm.Models;

namespace DataAccess.Repositories
{
    public interface IWalletRepository: IRepository<Wallet>
    {
        // Additional methods specific to Wallet can be added here if needed
        Task<IEnumerable<Wallet?>> GetByOwnerAsync(Guid id);
    }
}