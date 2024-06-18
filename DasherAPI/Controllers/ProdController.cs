using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using DasherAPI.Repositories;
using DasherAPI.Modele;

namespace DasherAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProdsController : ControllerBase
    {
        private readonly IProdRepository _prodRepository;
          
        public ProdsController(IProdRepository prodRepository) 
        {
            _prodRepository = prodRepository;
        }

        [HttpGet("most-liked")]
        public async Task<ActionResult<IEnumerable<Product>>> GetMostLikedProducts()
        {
            var products = await _prodRepository.GetMostLikedProductsAsync();
            return Ok(products);
        }

        [HttpGet("most-disliked")]
        public async Task<ActionResult<IEnumerable<Product>>> GetMostDislikedProducts()
        {
            var products = await _prodRepository.GetMostDislikedProductsAsync();
            return Ok(products);
        }

        [HttpGet("most-sold")]
        public async Task<ActionResult<IEnumerable<Product>>> GetMostSoldProducts()
        {
            var products = await _prodRepository.GetMostSoldProductsAsync();
            return Ok(products);
        }
    }
}
