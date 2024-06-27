using DasherAPI.DTO;

namespace DasherAPI.Interfaces
{
    public interface IWalletService
    {
        Task<WalletDTO> GetWalletByUserId(int userId);
        Task<WalletDTO> AddOrUpdateWallet(WalletDTO walletDto);
    }
}
