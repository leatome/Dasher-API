using DasherAPI.Data;
using DasherAPI.Interfaces;
using DasherAPI.Modele;
using Microsoft.EntityFrameworkCore;

namespace DasherAPI.Repositories
{
    public class RegistrationRepository : IRegistration
    {
        private readonly AppDbContext _context;

        public RegistrationRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task RegistUserAsync(int videoId, int userId)
        {
            // Vérifie si l'utilisateur a déjà enregistré la vidéo
            var existingSave = await _context.Registrations.FirstOrDefaultAsync(save => save.VideoId_Video == videoId && save.UserId_User == userId);

            if (existingSave != null)
            {
                // Supprime l'enregistrement
                _context.Registrations.Remove(existingSave);
                var videoSave = await _context.Videos.FindAsync(videoId);
                if (videoSave != null)
                {
                    videoSave.Number_Of_Registration--;
                }
            }
            else
            {
                // Ajoute l'enregistrement
                var newSave = new Registration
                {
                    VideoId_Video = videoId,
                    UserId_User = userId
                };
                _context.Registrations.Add(newSave);

                // Récupère la vidéo et met à jour le nb d'enregistrement
                var video = await _context.Videos.FindAsync(videoId);
                if (video != null)
                {
                    video.Number_Of_Registration++;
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
