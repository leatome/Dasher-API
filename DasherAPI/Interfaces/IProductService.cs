using DasherAPI.Modele;

namespace DasherAPI.Interfaces
{
    public interface IProductService
    {
        Task AddProduct(Product Product);
        Task<List<Product>> GetProducts();
        Task<Product> GetProductByVideoIdAsync(int videoId);
    }
}
