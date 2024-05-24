using System.ComponentModel.DataAnnotations;

namespace DasherAPI.Modele
{
    public class Follower
    {
        [Key]

        public int Id_Follower { get; set; } // l'id de la personne qui follow

        // Propriété de clé étrangère
        public int Id_Company { get; set; }
        public int Id_User { get; set; }

        //public User User { get; set; }
    }
}
