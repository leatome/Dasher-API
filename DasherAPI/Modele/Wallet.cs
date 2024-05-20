using System.ComponentModel.DataAnnotations.Schema;

namespace DasherAPI.Modele
{
    public class Wallet
    {
        public int Id_Wallet { get; set; }
        public string Name { get; set; }
        public int Rib { get; set; }

        // Propriété de clé étrangère
        public int Id_User { get; set; }
        //public User User { get; set; }
        public virtual User User { get; set; }
        //public int Id_Video { get; set; }
        //public Video Video { get; set; }
    }
}
