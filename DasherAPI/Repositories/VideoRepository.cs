using DasherAPI.Modele;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DasherAPI.Data;

namespace DasherAPI.Repositories
{
    public interface IVideoService
    {
        // Pour récup une liste de vidéos aléatoires
        Task<List<Video>> GetRandomVideosAsync();
    }

    public class VideoRepository : IVideoService
    {
        private readonly AppDbContext _context;

        public VideoRepository(AppDbContext context)
        {
            _context = context;
        }

        // Pour récup des vidéos aléatoires
        public async Task<List<Video>> GetRandomVideosAsync()
        {
            return await _context.Videos
                .OrderBy(v => Guid.NewGuid()) // vidéos aléatoires
                .ToListAsync(); // conversion du res en liste asynch
        }
    }
}
