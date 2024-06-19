using DasherAPI.Data;
using DasherAPI.DTO;
using DasherAPI.Interfaces;
using DasherAPI.Modele;
using Microsoft.EntityFrameworkCore;

namespace DasherAPI.Repositories
{
    public class CommentRepository : IComment
    {
        private readonly AppDbContext _context;

        public CommentRepository(AppDbContext context)
        {
            _context = context;
        }

        // ajout d'un commentaire
        public async Task AddCommentAsync(int videoId, int userId, string content)
        {
            var newComment = new Comment
            {
                VideoId_Video = videoId,
                UserId_User = userId,
                Publication_Date = DateTimeOffset.Now.ToUniversalTime(),
                Contents = content
            };
            _context.Comments.Add(newComment);
            await _context.SaveChangesAsync();
        }

        // suppression de son propre commentaire 
        public async Task DeleteCommentAsync(int Id_Comment, int videoId, int userId)
        {
            var comment = await _context.Comments.FirstOrDefaultAsync(c => c.Id_Comment == Id_Comment && c.VideoId_Video == videoId && c.UserId_User == userId);
            if (comment != null)
            {
                _context.Comments.Remove(comment);
                await _context.SaveChangesAsync();
            }
        }

        // modification d'un commentaire
        public async Task UpdateCommentAsync(int Id_Comment, int videoId, int userId, string content)
        {
            var comment = await _context.Comments.FirstOrDefaultAsync(c => c.Id_Comment == Id_Comment && c.VideoId_Video == videoId && c.UserId_User == userId);
            if(comment != null)
            {
                comment.Contents = content;
                _context.Comments.Update(comment);
                await _context.SaveChangesAsync();
            }
        }

        /*public async Task<List<Comment>> GetAllCommentsAsync()
        {
            return await _context.Comments.OrderBy(c => c.Publication_Date).ToListAsync();
        }*/
        /*public async Task<List<CommentDto>> GetAllCommentsAsync()
        {
            var comments = await _context.Comments
                                         .OrderBy(c => c.Publication_Date)
                                         .ToListAsync();

            return comments.Select(c => new CommentDto
            {
                //Id_Comment = c.Id_Comment,
                UserId_User = c.UserId_User,
                Contents = c.Contents,
                TimeAgo = GetTimeAgo(c.Publication_Date)
            }).ToList();
        }*/

        // récupération des commentaires d'une vidéo par date de publication
        public async Task<List<CommentDto>> GetAllCommentsAsync(int videoId)
        {
            var comments = await _context.Comments.Include(c => c.User).Where(c => c.VideoId_Video == videoId).OrderBy(c => c.Publication_Date).ToListAsync();

            return comments.Select(c => new CommentDto
            {
                Contents = c.Contents,
                UserName = c.User.Name,
                TimeAgo = GetTimeAgo(c.Publication_Date)
            }).ToList();
        }

        private string GetTimeAgo(DateTimeOffset? publicationDate)
        {
            if (publicationDate == null)
            {
                return "Date inconnue";
            }

            var now = DateTimeOffset.UtcNow;
            var timeSpan = now - publicationDate.Value;

            if (timeSpan.TotalSeconds < 60)
            {
                return $"{(int)timeSpan.TotalSeconds} seconde{((int)timeSpan.TotalSeconds > 1 ? "s" : "")}";
            }
            else if (timeSpan.TotalMinutes < 60)
            {
                return $"{(int)timeSpan.TotalMinutes} minute{((int)timeSpan.TotalMinutes > 1 ? "s" : "")}";
            }
            else if (timeSpan.TotalHours < 24)
            {
                return $"{(int)timeSpan.TotalHours} heure{((int)timeSpan.TotalHours > 1 ? "s" : "")}";
            }
            else
            {
                return $"{(int)timeSpan.TotalDays} jour{((int)timeSpan.TotalDays > 1 ? "s" : "")}";
            }
        }
    }
}
