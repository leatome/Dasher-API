using DasherAPI.DTO;
using DasherAPI.Modele;

namespace DasherAPI.Interfaces
{
    public interface ICartProductRepository
    {
        Task<List<ProductDTO>> GetProductsByUserIdAsync(int userId);
        Task<decimal> GetCartByUserIdAsync(int userId);
        Task<List<CartProductsDTO>> GetCartsProductByUserIdAsync(int userId);
        Task<List<ProductWithCartProductsDTO>> GetProductsWithCartProductsByUserIdAsync(int userId);
        Task AddProductCartAsync(int videoId, int userId);
    }
}
