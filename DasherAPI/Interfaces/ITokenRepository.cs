using DasherAPI.DTO;

namespace DasherAPI.Interfaces
{
    public interface ITokenRepository<Entity>
    {
        Task<Entity> GetById(int id);
        Task Create(Entity entity);
        Task Update(Entity entity);
        Task Delete(Entity entity);
    }
}
