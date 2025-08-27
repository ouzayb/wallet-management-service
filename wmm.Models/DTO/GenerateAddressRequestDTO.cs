using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace wmm.Models.DTO
{
    public class GenerateAddressRequestDTO
    {
        public string Network { get; set; } // e.g., "Bitcoin", "Ethereum", etc.
        public string DerivationPath { get; set; }
        public string Tag { get; set; }
        public string? Type { get; set; } // Optional, can be used to specify the type of address (e.g., "legacy", "segwit", etc.) for btc
        public string? NetworkName { get; set; } //optional, can be used to specify the network name (e.g., "mainnet", "testnet", etc.) for btc
    }
}