using DasherAPI.Data;
using DasherAPI.Interfaces;
using DasherAPI.Modele;
using DasherAPI.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DasherAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CartProductController : ControllerBase
    {
        private readonly ICartProductRepository _cartProductRepository;

        public CartProductController(ICartProductRepository cartProductRepository)
        {
            _cartProductRepository = cartProductRepository;
        }

        [HttpPost("/{videoId}/{userId}")]
        public async Task<ActionResult> AddProductCart(int videoId, int userId)
        {
            await _cartProductRepository.AddProductCartAsync(videoId, userId);
            return Ok();
        }
    }
}
