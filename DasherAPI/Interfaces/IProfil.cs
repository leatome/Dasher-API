using DasherAPI.DTO;

namespace DasherAPI.Interfaces
{
    public interface IProfil
    {
        Task<IEnumerable<SearchDTO>> SearchByIdAsync(int companyId);
        Task<IEnumerable<SearchDTO>> GetProductsByUserIdAsync(int userId);
    }
}
