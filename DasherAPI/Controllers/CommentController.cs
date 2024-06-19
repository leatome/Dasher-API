using DasherAPI.Interfaces;
using DasherAPI.Modele;
using Microsoft.AspNetCore.Mvc;

namespace DasherAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CommentController : ControllerBase
    {
        private readonly IComment _comment;

        public CommentController(IComment comment)
        {
            _comment = comment;
        }

        [HttpPost("comment/{videoId}/{userId}/{content}")]
        public async Task<ActionResult> CommentUser(int videoId, int userId, string content)
        {
            await _comment.AddCommentAsync(videoId, userId, content);
            return Ok();
        }

        [HttpDelete("comment/{Id_Comment}/{videoId}/{userId}")]
        public async Task<ActionResult> DeleteComment(int Id_Comment, int videoId, int userId)
        {
            await _comment.DeleteCommentAsync(Id_Comment, videoId, userId);
            return Ok();
        }

        [HttpPut("comment/{Id_Comment}/{videoId}/{userId}")]
        public async Task<ActionResult> UpdateComment(int Id_Comment, int videoId, int userId, string content)
        {
            await _comment.UpdateCommentAsync(Id_Comment, videoId, userId, content);
            return Ok();
        }

        [HttpGet("comment/{videoId}")]
        public async Task<ActionResult> GetAllComments(int videoId)
        {
            var comments = await _comment.GetAllCommentsAsync(videoId);
            return Ok(comments);
        }
    }
}
