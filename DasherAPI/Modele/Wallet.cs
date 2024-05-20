using System.ComponentModel.DataAnnotations;

namespace DasherAPI.Modele
{
    public class Wallet
    {
        [Key]

        public int Id_Wallet { get; set; }
        public string Name { get; set; }
        public string Rib { get; set; }
        public string Num_Wallet { get; set; } // trouver un moment de le cacher dans la db (que ce soit masquer)
        public DateTime Expiration_date { get; set; }
        public int Cvc { get; set; }

        // Propriété de clé étrangère
        public int Id_User { get; set; }
        public User User { get; set; }
        //public virtual User User { get; set; }
    }
}
