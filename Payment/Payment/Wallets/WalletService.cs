using System;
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
            var wallet = new Wallet(owner, currency);
            WalletMemoryRepository.Save(wallet);
            return wallet;
        }

        public IWallet GetWallet(string id)
        {
            return WalletMemoryRepository.FindWallet(id);
        }

        public void Contribute(IWallet wallet, IUser author, Money amount)
        {
            if (amount.Value <= 0)
            {
                throw new ArgumentException("Amount must be a positive value");
            }

            if (amount.Currency != wallet.Amount.Currency)
            {
                throw new ArgumentException("Currency must be the same as the wallet's");
            }

            wallet.AddAmount(amount);

            var existingShare = wallet.Shares.FirstOrDefault(s => s.Owner == author);

            if (existingShare != null)
            {
                existingShare.AddAmount(amount);
            }
            else
            {
                wallet.Shares.Add(new Share(author, wallet.Id, amount));
            }
        }
    }
}