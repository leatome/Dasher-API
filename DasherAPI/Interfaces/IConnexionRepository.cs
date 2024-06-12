namespace DasherAPI.Interfaces
{
    public interface IConnexionRepository<Entity>
    {
        Task<Entity> GetByMailAndPassword(string mail, string password);
    }
}
