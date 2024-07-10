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
        Task UpdateProductFromCartAsync(int Id_Product, int Id_User, int newQuantity, decimal newAmount);
        Task RemoveCartAsync(int Id_Product, int Id_User);
    }
}
