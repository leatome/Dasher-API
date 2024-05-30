using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DasherAPI.Modele
{
    public class Carts
    {
        [Key]

        public int Id_Cart { get; set; }
        //public int Quantity { get; set; }
        public decimal Total { get; set; }

        // Propriété de clé étrangère
        //un panier appartient qu'a un utilisateur => relation One-To-One
        [ForeignKey("UserId_User")]
        public int UserId_User { get; set; }
        public User User { get; set; }

        public List<CartProduct> CartProducts = new List<CartProduct>();

    }
}
