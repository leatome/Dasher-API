using DasherAPI.DTO;

namespace DasherAPI.Interfaces
{
    public interface ICompanyRepository<Entity>
    {
        Task<Entity> GetById(int id);
        Task<IEnumerable<Entity>> GetAll();
        Task Create(CompanyDTO entity);
        Task Update(Entity entity);
        Task Delete(Entity id);
    }
}
