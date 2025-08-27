namespace WalletManagementMicroservice.Singleton
{
    public static class StaticData
    {

        public static Dictionary<string, string> _walletTypes = new Dictionary<string, string>
        {
            { "Bitcoin", "BTC" },
            { "Ethereum", "ETH" },
            { "Litecoin", "LTC" },
            { "Ripple", "XRP" },
            { "Cardano", "ADA" }
        };

        public static Dictionary<string, string> keyValuePairs = new Dictionary<string, string>();
    }
}
