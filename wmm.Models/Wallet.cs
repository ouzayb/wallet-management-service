using System.ComponentModel.DataAnnotations;
using System.Net;

namespace wmm.Models
{
    public enum WalletType { HOT, COLD, SYSTEM }
    public enum WalletStatus { ACTIVE, INACTIVE}

    public class Wallet
    {
        [Key]
        public Guid WalletId { get; set; } = Guid.NewGuid();

        public Guid? UserId { get; set; }

        [Required]
        public WalletType Type { get; set; }

        [Required]
        public WalletStatus Status { get; set; } = WalletStatus.ACTIVE;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<Address> Addresses { get; set; } = new List<Address>();
    }
}
