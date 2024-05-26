using System.ComponentModel.DataAnnotations;

namespace DasherAPI.Modele
{
    public class Carts
    {
        [Key]

        public int Id_Cart { get; set; }
        public int Quantity { get; set; }

        // Propriété de clé étrangère
        //un panier appartient qu'a un utilisateur => relation One-To-One
        public User User { get; set; }

        //un panier peut contenir plusieurs produits => relation One-To-Many
        public List<Product> Products { get; set; } = new List<Product>();

    }
}
