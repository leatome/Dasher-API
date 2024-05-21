using DasherAPI.DTO;

namespace DasherAPI.Repositories
{
    public interface IUserRepository<Entity>
    {
        Task<Entity> GetById(int id);
        Task<IEnumerable<Entity>> GetAll();
        Task Create(UserDTO entity);
        Task Update(Entity entity);
        Task Delete(Entity id);
    }
}