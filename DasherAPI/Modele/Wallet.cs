using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DasherAPI.Modele
{
    public class Wallet
    {
        [Key]

        public int Id_Wallet { get; set; }
        public string Name { get; set; }
        public string? Rib { get; set; }
        public string? Num_Wallet { get; set; } // trouver un moment de le cacher dans la db (que ce soit masquer)
        public DateTimeOffset? Expiration_date { get; set; }
        public int? Cvc { get; set; }

        // Propriété de clé étrangère
        // un wallet peut etre associe a plusieurs utilisateurs => Many-To-Many
        [ForeignKey("UserId_User")]
        public int UserId_User { get; set; }
        public User User { get; set; }
    }
}
