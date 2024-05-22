using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using DasherAPI.Services;
using DasherAPI.Modele;

namespace DasherAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VideosController : ControllerBase
    {
        private readonly IVideoService _videoService;

        public VideosController(IVideoService videoService)
        {
            _videoService = videoService;
        }

        // récupération de vidéos aléatoires -> GET
        [HttpGet("random")]
        public async Task<ActionResult<List<Video>>> GetRandomVideos([FromQuery] int count = 10)
        {
            // pour obtenir des vidéos aléatoires
            var videos = await _videoService.GetRandomVideosAsync(count);
            return Ok(videos);
        }
    }
}
