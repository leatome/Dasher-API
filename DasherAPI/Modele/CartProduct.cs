using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using static DasherAPI.Modele.CartProduct;

namespace DasherAPI.Modele
{
    public class CartProduct
    {
        [Key]

        public int Id_CartProduct { get; set; }
        public int Quantity { get; set; }
        public decimal Amount { get; set; }

        // Propriété de clé étrangère
        //un panier appartient qu'a un utilisateur => relation One-To-One
        [ForeignKey("CartsId_Cart")]
        public int CartsId_Cart { get; set; }
        public Carts Carts { get; set; }

        //un panier peut contenir plusieurs produits => relation One-To-Many
        [ForeignKey("ProductId_Product")]
        public int ProductId_Product { get; set; }
        public Product Product { get; set; }
    }
}
