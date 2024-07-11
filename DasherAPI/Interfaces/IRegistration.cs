using Microsoft.AspNetCore.Mvc;

namespace DasherAPI.Interfaces
{
    public interface IRegistration
    {
        Task RegistUserAsync (int videoId, int userId);
        Task SaveChangesAsync();
    }
}
