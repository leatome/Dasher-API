using DasherAPI.Interfaces;
using DasherAPI.Modele;
using Microsoft.AspNetCore.Mvc;

namespace DasherAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SearchController : ControllerBase
    {
        private readonly ISearchRepository _search;

        public SearchController(ISearchRepository searchBySearch)
        {
            _search = searchBySearch;
        }

        [HttpGet("search/{search}")]
        public async Task<ActionResult> Search(string search)
        {
            if (string.IsNullOrEmpty(search))
            {
                return BadRequest("Search term cannot be empty.");
            }

            var matchingIds = await _search.SearchAsync(search);

            if (!matchingIds.Any())
            {
                return NotFound("No matching videos found.");
            }

            return Ok(matchingIds);
        }

        [HttpGet("category")]
        public async Task<ActionResult> GetCategoryNames()
        {
            var categoryNames = await _search.SearchByCategoryAsync();
            return Ok(categoryNames);
        }

        [HttpGet("category/{categoryId}")]
        public async Task<ActionResult> GetVideosByCategory(int categoryId)
        {
            var matchingIds = await _search.SearchByIdCategoryAsync(categoryId);

            if (!matchingIds.Any())
            {
                return NotFound("No videos found for the specified category.");
            }

            return Ok(matchingIds);
        }
    }
}
