using DasherAPI.Modele;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DasherAPI.Data;
using DasherAPI.Interfaces;
using DasherAPI.Controllers;

namespace DasherAPI.Repositories
{
    public class ProductRepository : IProductService
    {
        private readonly AppDbContext _context;
        private readonly ILogger<ProductRepository> _logger;

        public ProductRepository(AppDbContext context, ILogger<ProductRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task AddProduct(Product Product)
        {
            try
            {
                _context.Products.Add(Product);
                await _context.SaveChangesAsync();
                _logger.LogInformation($"Product {Product.Name} added successfully with ID {Product.Id_Product}");
            }
            catch (Exception e)
            {
                _logger.LogError(e, "An error occurred while adding the product.");
            }
        }

        public async Task<List<Product>> GetProducts()
        {
            return await _context.Products
                .OrderBy(v => v.Name)
                .ToListAsync();
        }

        public async Task<Product> GetProductByVideoIdAsync(int videoId)
        {
            // pour trouver l'id du produit dans la table Video
            var video = await _context.Videos.FirstOrDefaultAsync(v => v.Id_Video == videoId);
            if (video == null)
            {
                return null;
            }

            // utilise l'id du produit trouvé pour rechercher le produit dans la table Product
            var product = await _context.Products.FirstOrDefaultAsync(p => p.Id_Product == video.ProductId_Product);
            return product;
        }

        public async Task UpdateStockAvailable(int id_product, int newStock)
        {
            var product =  await _context.Products.FirstOrDefaultAsync(p => p.Id_Product == id_product);

            product.Stock_Available = newStock;
            await _context.SaveChangesAsync();
        }
    }
}
