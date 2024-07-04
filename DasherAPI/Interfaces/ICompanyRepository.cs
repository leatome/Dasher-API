using DasherAPI.DTO;
using DasherAPI.Modele;

namespace DasherAPI.Interfaces
{
    public interface ICompanyRepository<Entity>
    {
        Task<Entity> GetById(int id);
        Task<IEnumerable<Entity>> GetAll();
        Task Create(Company entity);
        Task UpdatePassword(int id, string password);
        Task Delete(int id);
        Task UpdatePhoto(Company company);
        Task UpdateWithoutPasswordPhoto(Company company);
    }
}
