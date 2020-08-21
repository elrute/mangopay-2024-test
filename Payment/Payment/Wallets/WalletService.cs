using System.Collections.Generic;
using System.Linq;
using Payment.Core;
using Payment.Core.Contract.Model;
using Payment.Core.Contract.Service;

namespace Payment.Wallets
{
    public class WalletService : IWalletService
    {
        public IWallet CreateWallet(IUser owner, Currency currency)
        {
            var wallet = new Wallet(owner, Currency.EUR);
            WalletMemoryRepository.Save(wallet);
            return wallet;
        }

        public IWallet GetWallet(string id)
        {
            return WalletMemoryRepository.FindWallet(id);
        }

        public void Contribute(IWallet wallet, IUser author, Money amount)
        {
            wallet.AddAmount(amount);
            wallet.Shares.Add(new Share(author, wallet.Id, amount));
        }
    }
}