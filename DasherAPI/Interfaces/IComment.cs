using DasherAPI.DTO;
using DasherAPI.Modele;
using System.Xml.Linq;

namespace DasherAPI.Interfaces
{
    public interface IComment
    {
        Task AddCommentAsync(int videoId, int userId, string content);
        Task DeleteCommentAsync(int Id_Comment, int videoId, int userId);
        Task UpdateCommentAsync(int Id_Comment, int videoId, int userId, string content);
        //Task<List<Comment>> GetAllCommentsAsync();
        Task<List<CommentDto>> GetAllCommentsAsync(int videoId);

    }
}
