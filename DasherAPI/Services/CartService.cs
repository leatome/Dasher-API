using DasherAPI.DTO;
using DasherAPI.Interfaces;
using DasherAPI.Modele;
using Microsoft.EntityFrameworkCore;
using DasherAPI.Repositories;

namespace DasherAPI.Services
{
    public class CartService
    {
        private readonly ICartProductRepository _cartProductRepository;

        public CartService(ICartProductRepository cartProductRepository)
        {
            _cartProductRepository = cartProductRepository;
        }

        public async Task<List<CartProductsDTO>> GetCartsProductForUserAsync(int userId)
        {
            return await _cartProductRepository.GetCartsProductByUserIdAsync(userId);
        }

        public async Task<List<ProductDTO>> GetProductsForUserAsync(int userId)
        {
            return await _cartProductRepository.GetProductsByUserIdAsync(userId);
        }

        public async Task<decimal> GetCartForUserAsync(int userId)
        {
            return await _cartProductRepository.GetCartByUserIdAsync(userId);
        } 
    }
}
