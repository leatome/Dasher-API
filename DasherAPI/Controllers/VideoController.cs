using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
<<<<<<< HEAD
using DasherAPI.Repositories;
=======
using DasherAPI.Services;
>>>>>>> bacc6f9 (feat : ajout de la récupération des vidéos à envoyer dans react par l'API)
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
<<<<<<< HEAD
        public async Task<ActionResult<List<Video>>> GetRandomVideos()
        {
            // pour obtenir des vidéos aléatoires
            var videos = await _videoService.GetRandomVideosAsync();
=======
        public async Task<ActionResult<List<Video>>> GetRandomVideos([FromQuery] int count = 10)
        {
            // pour obtenir des vidéos aléatoires
            var videos = await _videoService.GetRandomVideosAsync(count);
>>>>>>> bacc6f9 (feat : ajout de la récupération des vidéos à envoyer dans react par l'API)
            return Ok(videos);
        }
    }
}
