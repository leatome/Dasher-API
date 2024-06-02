using DasherAPI.DTO;

namespace DasherAPI.Interfaces
{
    public interface ICustomerRepository<Entity>
    {
        Task<Entity> GetById(int id);
        Task<IEnumerable<Entity>> GetAll();
        Task Create(CustomerDTO entity);
        Task Update(Entity entity);
        Task Delete(Entity id);
    }
}