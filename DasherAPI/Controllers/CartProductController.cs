using DasherAPI.Data;
using DasherAPI.Interfaces;
using DasherAPI.Modele;
using DasherAPI.Repositories;
using DasherAPI.Services;
using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DasherAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CartProductController : ControllerBase
    {
        private readonly ICartProductRepository _cartProductRepository;
        private readonly CartService _cartService;

        public CartProductController(ICartProductRepository cartProductRepository, CartService cartService)
        {
            _cartProductRepository = cartProductRepository;
            _cartService = cartService;
        }

        [HttpGet("product/{userId}")]
        public async Task<IActionResult> GetProductsByUserId(int userId)
        {
            try
            {
                var products = await _cartService.GetProductsForUserAsync(userId);
                return Ok(products);
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        [HttpGet("cart/{userId}")]
        public async Task<IActionResult> GetCartByUserId(int userId)
        {
            try
            {
                var total = await _cartService.GetCartForUserAsync(userId);
                return Ok(new { Total = total });
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        [HttpGet("cartsproduct/{userId}")]
        public async Task<IActionResult> GetCartProducts(int userId)
        {
            try
            {
                var cartProducts = await _cartService.GetCartsProductForUserAsync(userId);
                return Ok(cartProducts);
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        [HttpGet("twoinone/{userId}")]
        public async Task<IActionResult> GetProductsWithCartProductsByUserId(int userId)
        {
            try
            {
                var productsWithCartInfo = await _cartProductRepository.GetProductsWithCartProductsByUserIdAsync(userId);
                return Ok(productsWithCartInfo);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("/{videoId}/{userId}")]
        public async Task<ActionResult> AddProductCart(int videoId, int userId)
        {
            await _cartProductRepository.AddProductCartAsync(videoId, userId);
            return Ok();
        }

        [HttpPut("{Id_Product}&{Id_User}&{newQuantity}&{newAmount}")]
        public async Task<ActionResult> UpdateProductFromCart(int Id_Product, int Id_User, int newQuantity, decimal newAmount)
        {
            await _cartProductRepository.UpdateProductFromCartAsync(Id_Product, Id_User, newQuantity, newAmount);
            return Ok();
        }

        [HttpDelete("{Id_Product}&{Id_User}")]
        public async Task<ActionResult> RemoveCartAsync(int Id_Product, int Id_User)
        {
            await _cartProductRepository.RemoveCartAsync(Id_Product, Id_User);
            return Ok();
        }
        
    }
}
