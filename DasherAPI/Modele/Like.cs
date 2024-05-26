using System.ComponentModel.DataAnnotations;

namespace DasherAPI.Modele
{
    public class Like
    {
        [Key]

        public int Id_Like { get; set; }

        // Propriété de clé étrangère
        public Video Video { get; set; }
        public User User { get; set; }
    }
}
