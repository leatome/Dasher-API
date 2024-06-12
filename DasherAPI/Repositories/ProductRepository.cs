using DasherAPI.Modele;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DasherAPI.Data;

namespace DasherAPI.Repositories
{
    public interface IProductService
    {
        Task AddProduct(Product Product);
        Task<List<Product>> GetProducts();
    }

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
    }
}
