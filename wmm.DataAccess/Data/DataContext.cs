using Microsoft.EntityFrameworkCore;
using wmm.Models;

namespace wmm.DataAccess.Data
{
    public class DataContext : DbContext
    {
        public DataContext(DbContextOptions<DataContext> options) : base(options)
        {

        }


        public DbSet<Wallet> Wallets { get; set; }
        public DbSet<Address> Adresses { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }
    }
}
