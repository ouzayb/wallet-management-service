
namespace DataAccess.Repositories
{
    public interface IUnitOfWork
    {
        IAddressRepository Addresses { get; }
        IWalletRepository Wallets { get; }


        Task<int> CommitAsync();
    }
}