using DasherAPI.Modele;
using System.ComponentModel.DataAnnotations.Schema;

namespace DasherAPI.DTO
{
    public class CommentDto
    {
        public string UserName { get; set; }
        public string Contents { get; set; }
        public string TimeAgo { get; set; }
    }

}
