using System.ComponentModel.DataAnnotations;

namespace DasherAPI.Modele
{
    public class Wallet
    {
        [Key]

        public int Id_Wallet { get; set; }
        public string Name { get; set; }
        public int Rib { get; set; }

        // Propriété de clé étrangère
        public int Id_User { get; set; }
        public User User { get; set; }
        //public virtual User User { get; set; }
    }
}
