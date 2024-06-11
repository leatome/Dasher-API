using DasherAPI.DTO;
using DasherAPI.Modele;

namespace DasherAPI.Interfaces
{
    public interface ICompanyRepository<Entity>
    {
        Task<Entity> GetById(int id);
        Task<IEnumerable<Entity>> GetAll();
        Task Create(Company entity);
        Task Update(Entity entity);
        Task Delete(int id);
        Task<Entity> GetByMailAndPassword(string mail, string password);
    }
}
