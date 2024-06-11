using DasherAPI.DTO;
using DasherAPI.Modele;

namespace DasherAPI.Interfaces
{
    public interface ICustomerRepository<Entity>
    {
        Task<Entity> GetById(int id);
        Task<IEnumerable<Entity>> GetAll();
        Task Create(Customer entity);
        Task Update(Entity entity);
        Task Delete(int id);
        Task<Entity> GetByMailAndPassword(string mail, string password);
    }
}