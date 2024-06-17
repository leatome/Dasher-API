using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using DasherAPI.Data;
using DasherAPI.Modele;

namespace DasherAPI.Repositories
{
    public class ProdRepository : IProdRepository
    {
        private readonly AppDbContext _context;

        public ProdRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Product>> GetMostLikedProductsAsync()
        {
            return await _context.Products.OrderByDescending(p => p.Likes).ToListAsync();
        }

        public async Task<IEnumerable<Product>> GetMostDislikedProductsAsync()
        {
            return await _context.Products.OrderByDescending(p => p.Dislikes).ToListAsync();
        }

        public async Task<IEnumerable<Product>> GetMostSoldProductsAsync()
        {
            return await _context.Products.OrderByDescending(p => p.Sold).ToListAsync();
        }
    }
}
