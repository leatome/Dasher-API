using DasherAPI.Modele;
using System.Threading.Tasks;

namespace DasherAPI.Interfaces
{
    public interface IWalletRepository
    {
        Task<Wallet> GetByUserId(int userId);
        Task Add(Wallet wallet);
        Task Update(Wallet wallet);
    }
}
