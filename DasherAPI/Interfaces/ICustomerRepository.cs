using DasherAPI.DTO;
using DasherAPI.Modele;

namespace DasherAPI.Interfaces
{
    public interface ICustomerRepository<Entity>
    {
        Task<Entity> GetById(int id);
        Task<IEnumerable<Entity>> GetAll();
        Task Create(Customer entity);
        Task UpdatePassword(int id, string password);
        Task Delete(int id);
        Task UpdatePhoto(Customer customer);
        Task UpdateWithoutPasswordPhoto(Customer customer);
    }
}