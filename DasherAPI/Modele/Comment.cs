using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DasherAPI.Modele
{
    public class Comment
    {
        [Key]

        public int Id_Comment { get; set; }
        public DateTimeOffset? Publication_Date { get; set; }
        public string Contents {  get; set; }

        // Propriété de clé étrangère
        //une vidéo peut avoir plusieurs commentaires => relation Many-To-One
        [ForeignKey("VideoId_Video")]
        public int VideoId_Video { get; set; }
        public Video Video { get; set; }

        //un utilisateur peut poster plusieurs commentaires => relation Many-To-One
        [ForeignKey("UserId_User")]
        public int UserId_User { get; set; }
        public User User { get; set; }
    }
}
