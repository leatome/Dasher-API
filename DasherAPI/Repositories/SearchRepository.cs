using DasherAPI.Data;
using DasherAPI.Modele;
using DasherAPI.Interfaces;
using Microsoft.EntityFrameworkCore;
using DasherAPI.DTO;
using Microsoft.AspNetCore.Mvc;

namespace DasherAPI.Repositories
{
    public class SearchRepository : ISearchRepository
    {
        private readonly AppDbContext _context;

        public SearchRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<SearchDTO>> SearchAsync(string search)
        {
            search = search.ToLower();

            var matchingVideos = await _context.Videos
                .Where(v => v.Title.ToLower().Contains(search) || v.Description.ToLower().Contains(search))
                .Select(v => new SearchDTO
                {
                    Title = v.Title,
                    Description = v.Description,
                    UserName = _context.Users.Where(u => u.Id_User == v.CompanyId_User).Select(u => u.Name).FirstOrDefault()
                })
                .ToListAsync();

            return matchingVideos;
        }


        public async Task<IEnumerable<object>> SearchByCategoryAsync()
        {
            return await _context.Categories.Select(c => new { c.Id_Category, c.Name }).ToListAsync();
        }

        public async Task<IEnumerable<SearchDTO>> SearchByIdCategoryAsync(int categoryId)
        {
            var videos = await _context.Videos
                .Where(v => v.CategoryId_Category == categoryId)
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
