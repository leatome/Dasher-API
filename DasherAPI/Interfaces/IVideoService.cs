using DasherAPI.DTO;
using DasherAPI.Modele;
using Microsoft.AspNetCore.Mvc;

namespace DasherAPI.Interfaces
{
    public interface IVideoService<Entity>
    {
        Task<List<Entity>> GetRandomVideosAsync();
        Task AddLikeAsync(int videoId, int userId);
        Task AddDislikeAsync(int videoId, int userId);
    }
}
