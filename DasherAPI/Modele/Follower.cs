using System.ComponentModel.DataAnnotations;

namespace DasherAPI.Modele
{
    public class Follower
    {
        [Key]

        public int Id_Follower { get; set; }

        // Propriété de clé étrangère
        public int Id_User { get; set; }
        public User User { get; set; }
    }
}
