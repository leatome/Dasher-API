using DasherAPI.DTO;
using DasherAPI.Modele;

namespace DasherAPI.Interfaces
{
    public interface ISearchRepository
    {
        Task<IEnumerable<SearchDTO>> SearchAsync(string search);
        Task<IEnumerable<string>> SearchByCategoryAsync();
        Task<IEnumerable<SearchDTO>> SearchByIdCategoryAsync(int categoryId);
    }
}
