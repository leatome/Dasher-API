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

        public async Task<Product> GetProductByVideoIdAsync(int videoId)
        {
            try
            {
                // Recherche de la vidéo avec l'ID spécifié
                var video = await _context.Videos
                    .AsNoTracking()
                    .FirstOrDefaultAsync(v => v.Id_Video == videoId);

                if (video != null)
                {
                    // Récupération du produit associé à cette vidéo avec les informations limitées
                    var product = await _context.Products
                        .AsNoTracking()
                        .FirstOrDefaultAsync(p => p.Id_Product == video.ProductId_Product);

                    return product; // Retourne le produit trouvé (ou null si non trouvé)
                }
                else
                {
                    return null; // Retourne null si la vidéo n'est pas trouvée
                }
            }
            catch (Exception ex)
            {
                // Gestion des exceptions ici
                Console.WriteLine($"Une erreur s'est produite : {ex.Message}");
                throw; // Vous pouvez choisir de gérer l'erreur différemment selon vos besoins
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
