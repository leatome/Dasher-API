using DasherAPI.Modele;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DasherAPI.Data;
using DasherAPI.Interfaces;

namespace DasherAPI.Repositories
{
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

        // Gère les likes
        public async Task AddLikeAsync(int videoId, int userId)
        {
            // Vérifie si l'utilisateur a déjà liké la vidéo
            var existingLike = await _context.Likes.FirstOrDefaultAsync(like => like.VideoId_Video == videoId && like.UserId_User == userId);

            if (existingLike != null)
            {
                // Supprime le like existant
                _context.Likes.Remove(existingLike);
                var videoWithLike = await _context.Videos.FindAsync(videoId);
                if (videoWithLike != null)
                {
                    videoWithLike.Number_Of_Likes--;
                }
            }
            else
            {
                // Vérifie si l'utilisateur a déjà disliké la vidéo
                var existingDislike = await _context.Dislikes.FirstOrDefaultAsync(dislike => dislike.VideoId_Video == videoId && dislike.UserId_User == userId);

                if (existingDislike != null)
                {
                    _context.Dislikes.Remove(existingDislike);
                    var videoWithDislike = await _context.Videos.FindAsync(videoId);
                    if (videoWithDislike != null)
                    {
                        videoWithDislike.Number_of_Dislikes--;
                    }
                }

                // Ajoute le like
                var newLike = new Like
                {
                    VideoId_Video = videoId,
                    UserId_User = userId
                };
                _context.Likes.Add(newLike);

                // Récupère la vidéo et met à jour le nb de likes
                var video = await _context.Videos.FindAsync(videoId);
                if (video != null)
                {
                    video.Number_Of_Likes++;
                }
            }

            await _context.SaveChangesAsync();
        }


        // Gère les dislikes
        public async Task AddDislikeAsync(int videoId, int userId)
        {
            // Vérifie si l'utilisateur a déjà disliké la vidéo
            var existingDislike = await _context.Dislikes.FirstOrDefaultAsync(dislike => dislike.VideoId_Video == videoId && dislike.UserId_User == userId);

            if (existingDislike != null)
            {
                // Supprime le dislike existant
                _context.Dislikes.Remove(existingDislike);
                var videoWithDislike = await _context.Videos.FindAsync(videoId);
                if (videoWithDislike != null)
                {
                    videoWithDislike.Number_of_Dislikes--;
                }
            }
            else
            {
                // Vérifie si l'utilisateur a déjà liké la vidéo
                var existingLike = await _context.Likes.FirstOrDefaultAsync(like => like.VideoId_Video == videoId && like.UserId_User == userId);

                if (existingLike != null)
                {
                    _context.Likes.Remove(existingLike);
                    var videoWithLike = await _context.Videos.FindAsync(videoId);
                    if (videoWithLike != null)
                    {
                        videoWithLike.Number_Of_Likes--;
                    }
                }

                // Ajoute le dislike
                var newDislike = new Dislike
                {
                    VideoId_Video = videoId,
                    UserId_User = userId
                };
                _context.Dislikes.Add(newDislike);

                // Récupère la vidéo et met à jour le nb de dislikes
                var video = await _context.Videos.FindAsync(videoId);
                if (video != null)
                {
                    video.Number_of_Dislikes++;
                }
            }

            await _context.SaveChangesAsync();
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
