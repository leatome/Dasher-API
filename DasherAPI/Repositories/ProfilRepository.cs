using DasherAPI.Data;
using DasherAPI.DTO;
using DasherAPI.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DasherAPI.Repositories
{
    public class ProfilRepository : IProfil
    {
        private readonly AppDbContext _context;

        public ProfilRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<SearchDTO>> SearchByIdAsync(int companyId)
        {
            var videos = await _context.Videos
                .Where(v => v.CompanyId_User == companyId)
                .Select(v => new SearchDTO
                {
                    Title = v.Title,
                    Description = v.Description,
                    UserName = _context.Users.Where(u => u.Id_User == v.CompanyId_User).Select(u => u.Name).FirstOrDefault()
                })
                .ToListAsync();

            return videos;
        }

        public async Task<IEnumerable<SearchDTO>> GetProductsByUserIdAsync(int userId)
        {
            var videoIds = await _context.Registrations.Where(r => r.UserId_User == userId).Select(r => r.VideoId_Video).ToListAsync();

            var videos = await _context.Videos.Where(v => videoIds.Contains(v.Id_Video))
                .Select(v => new SearchDTO
                {
                    Title = v.Title,
                    Description = v.Description,
                    UserName = _context.Users.Where(u => u.Id_User == v.CompanyId_User).Select(u => u.Name).FirstOrDefault()
                })
                .ToListAsync();

            return videos;
        }
    }
}
