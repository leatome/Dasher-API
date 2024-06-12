using DasherAPI.Modele;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DasherAPI.Data;

namespace DasherAPI.Repositories
{
    public interface IVideoService
    {
        // Pour récupérer une liste de vidéos aléatoires
        Task<List<Video>> GetRandomVideosAsync();
        Task AddVideo(Video video);
    }

    public class VideoRepository : IVideoService
    {
        private readonly AppDbContext _context;
        private readonly ILogger<VideoRepository> _logger;

        public VideoRepository(AppDbContext context, ILogger<VideoRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        // Pour récupérer des vidéos aléatoires
        public async Task<List<Video>> GetRandomVideosAsync()
        {
            try
            {
                var videos = await _context.Videos
                    .OrderBy(v => Guid.NewGuid()) // vidéos aléatoires
                    .ToListAsync(); // conversion du résultat en liste asynchrone

                _logger.LogInformation("Successfully retrieved random videos.");
                return videos;
            }
            catch (Exception e)
            {
                _logger.LogError($"Error retrieving random videos: {e.Message}");
                throw;
            }
        }

        public async Task AddVideo(Video video)
        {
            try
            {
                _context.Videos.Add(video);
                await _context.SaveChangesAsync();
                _logger.LogInformation($"Video {video.Title} added successfully.");
            }
            catch (Exception e)
            {
                _logger.LogError($"Error adding video {video.Title}: {e.Message}");
                throw;
            }
        }
    }
}
