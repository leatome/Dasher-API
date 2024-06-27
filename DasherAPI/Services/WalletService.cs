using DasherAPI.DTO;
using DasherAPI.Interfaces;
using DasherAPI.Modele;

namespace DasherAPI.Services
{
    public class WalletService : IWalletService
    {
        private readonly IWalletRepository _walletRepository;

        public WalletService(IWalletRepository walletRepository)
        {
            _walletRepository = walletRepository;
        }

        public async Task<WalletDTO> GetWalletByUserId(int userId)
        {
            var wallet = await _walletRepository.GetByUserId(userId);
            if (wallet == null) return null;

            return new WalletDTO
            {
                Name = wallet.Name,
                Rib = wallet.Rib,
                Num_Wallet = wallet.Num_Wallet,
                Expiration_date = wallet.Expiration_date ?? DateTimeOffset.MinValue,
                Cvc = wallet.Cvc ?? 0,
                UserId_User = wallet.UserId_User
            };
        }

        public async Task<WalletDTO> AddOrUpdateWallet(WalletDTO walletDto)
        {
            var wallet = await _walletRepository.GetByUserId(walletDto.UserId_User);
            if (wallet == null)
            {
                wallet = new Wallet
                {
                    Name = walletDto.Name,
                    Rib = walletDto.Rib,
                    Num_Wallet = walletDto.Num_Wallet,
                    Expiration_date = walletDto.Expiration_date,
                    Cvc = walletDto.Cvc,
                    UserId_User = walletDto.UserId_User
                };
                await _walletRepository.Add(wallet);
            }
            else
            {
                wallet.Name = walletDto.Name;
                wallet.Rib = walletDto.Rib;
                wallet.Num_Wallet = walletDto.Num_Wallet;
                wallet.Expiration_date = walletDto.Expiration_date;
                wallet.Cvc = walletDto.Cvc;
                await _walletRepository.Update(wallet);
            }

            return walletDto;
        }
    }

}
