using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DasherAPI.Modele
{
    public class Follower
    {
        [Key]

        public int Id_Follower { get; set; } // l'id de la personne qui follow

        // Propriété de clé étrangère
        [ForeignKey("CompanyId_User")]
        public int CompanyId_User { get; set; }
        public Company Company { get; set; }

        [ForeignKey("UserId_User")]
        public int UserId_User { get; set; }
        public User User { get; set; }
    }
}
