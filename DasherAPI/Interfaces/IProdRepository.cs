using System.Collections.Generic;
using System.Threading.Tasks;
using DasherAPI.Modele;


namespace DasherAPI.Repositories
{
    public interface IProdRepository
    {
        Task<IEnumerable<Product>> GetMostLikedProductsAsync();
        Task<IEnumerable<Product>> GetMostDislikedProductsAsync();
        Task<IEnumerable<Product>> GetMostSoldProductsAsync();
    }
}
