using DasherAPI.Modele;
using Microsoft.AspNetCore.Mvc;

namespace DasherAPI.Interfaces
{
    public interface IProductService
    {
        Task AddProduct(Product Product);
        Task<List<Product>> GetProducts();
        Task<Product> GetProductByVideoIdAsync(int videoId);
        Task UpdateStockAvailable(int id_product, int newStock);
    }
}
