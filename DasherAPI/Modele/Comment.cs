using System.ComponentModel.DataAnnotations;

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
        public Video Video { get; set; }

        //un utilisateur peut poster plusieurs commentaires => relation Many-To-One
        public User User { get; set; }
    }
}
