using System.Collections.Generic;

namespace Payment.Wallets
{
    public class WalletMemoryRepository
    {
        private static Dictionary<string, Wallet> _wallets = new Dictionary<string, Wallet>();

        public static Wallet FindWallet(string id)
        {
            return _wallets.ContainsKey(id) ? _wallets[id] : null;
        }

        public static void Save(Wallet wallet)
        {
            _wallets.Add(wallet.Id, wallet);
        }
    }
}