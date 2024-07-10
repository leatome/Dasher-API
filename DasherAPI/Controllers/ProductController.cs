using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using DasherAPI.Repositories;
using DasherAPI.Interfaces;
using DasherAPI.Modele;

namespace DasherAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _ProductService;
        private readonly IVideoService _Videoservice;

        public ProductsController(IProductService ProductService, IVideoService VideoService)
        {
            _ProductService = ProductService;
            _Videoservice = VideoService;
        }
        [HttpGet("all")]
        public async Task<ActionResult<List<Product>>> GetProducts()
        {
            var products = await _ProductService.GetProducts();
            return Ok(products);
        }

        [HttpGet("{videoId}")]
        public async Task<ActionResult> GetProductByVideoId(int videoId)
        {
            var product = await _ProductService.GetProductByVideoIdAsync(videoId);
            if (product == null)
            {
                return NotFound();
            }
            return Ok(product);
        }

        [HttpPost("add")]
        public async Task<IActionResult> AddProduct([FromForm] ProductCreateModel model)
        {
            if (model.File == null || model.File.Length == 0)
            {
                return BadRequest("No file uploaded.");
            }

            var uploadsRootFolder = Path.Combine(Directory.GetCurrentDirectory(), "Video/resources/Video");
            if (!Directory.Exists(uploadsRootFolder))
            {
                Directory.CreateDirectory(uploadsRootFolder);
            }
            var newFileName = Path.GetRandomFileName() + Path.GetExtension(model.File.FileName);
            var filePath = Path.Combine(uploadsRootFolder, newFileName);
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await model.File.CopyToAsync(stream);
            }
            var product = new Product
            {
                Name = model.Name,
                Description = model.Description,
                Price = model.Price,
                Stock_Available = model.Stock_Available,
                CompanyId_User = 1 //par defaut 1
            };
            var video = new Video
            {
                Title = model.Name,
                Description = model.Description,
                Url = newFileName,
                CompanyId_User = 1,
                CategoryId_Category = 12,
                Number_Of_Views = model.Number_Of_Views,
                Number_Of_Likes = model.Number_Of_Likes,
                Number_Of_Registration = model.Number_Of_Registration,
                Publication_Date = model.Publication_Date,


            };
            try
            {
                await _ProductService.AddProduct(product);
                await _Videoservice.AddVideo(video);
                return Ok(new { message = "Product added successfully", filePath });
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpPut("{id_product}&{newStock}")]
        public async Task<IActionResult> UpdateStockAvailable(int id_product, int newStock)
        {
            try
            {
                await _ProductService.UpdateStockAvailable(id_product, newStock);
                return Ok();
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }
    }
}

public class ProductCreateModel
{
    public string Name { get; set; }
    public string Description { get; set; }
    public decimal Price { get; set; }
    public int Stock_Available { get; set; }
    public IFormFile File { get; set; }
    public int Number_Of_Views { get; set; }
    public int Number_Of_Likes { get; set; }
    public int Number_Of_Registration { get; set; }
    public DateTimeOffset? Publication_Date { get; set; }

}
