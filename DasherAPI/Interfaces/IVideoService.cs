using DasherAPI.DTO;
using DasherAPI.Modele;
using Microsoft.AspNetCore.Mvc;

namespace DasherAPI.Interfaces
{
    public interface IVideoService
    {
        Task<List<Video>> GetRandomVideosAsync();
        Task AddLikeAsync(int videoId, int userId);
        Task AddDislikeAsync(int videoId, int userId);
        Task AddVideo(Video video);
        Task SaveChangesAsync();
    }
}
