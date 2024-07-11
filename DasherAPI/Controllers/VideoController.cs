using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using DasherAPI.Repositories;
using DasherAPI.Modele;
using DasherAPI.Interfaces;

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
        public async Task<ActionResult<List<Video>>> GetRandomVideos()
        {
            // pour obtenir des vidéos aléatoires
            var videos = await _videoService.GetRandomVideosAsync();
            return Ok(videos);
        }

        // ajout d'un like à une vidéo elle même liée à un utilisateur -> POST
        [HttpPost("like/{videoId}/{userId}")]
        public async Task<ActionResult> AddLike(int videoId, int userId)
        {
            await _videoService.AddLikeAsync(videoId, userId);
            await _videoService.SaveChangesAsync();
            return Ok();
        }

        //ajout d'un dislike à une vidéo elle même liée à un utilisateur -> POST
        [HttpPost("dislike/{videoId}/{userId}")]
        public async Task<ActionResult> AddDislike(int videoId, int userId)
        {
            await _videoService.AddDislikeAsync(videoId, userId);
            await _videoService.SaveChangesAsync();
            return Ok();
        }
    }
}
