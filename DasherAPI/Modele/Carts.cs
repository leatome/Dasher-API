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

        /* [ForeignKey("ProductId_CartProduct")]
         public int ProductId_CartProduct { get; set; }
         public CartProduct CartProduct { get; set; }
        */

        //un panier peut contenir plusieurs produits => relation One-To-Many
        //[ForeignKey("ProductId_Product")]
        //public int ProductId_Product { get; set; }
        //public List<Product> Products = new List<Product>();
        public List<CartProduct> CartProducts = new List<CartProduct>();

    }
}
