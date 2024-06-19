using DasherAPI.Modele;

namespace DasherAPI.Interfaces
{
    public interface ICartProductRepository
    {
        Task AddProductCartAsync(int videoId, int userId);
    }
}
