using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace wmm.Models.DTO
{
    public class CreateWalletRequestDTO
    {
        public Guid? UserId { get; set; }
        public WalletType Type { get; set; }
    }
}
