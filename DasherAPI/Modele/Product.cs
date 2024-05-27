using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DasherAPI.Modele
{
    public class Product
    {
        [Key]

        public int Id_Product { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public int Stock_Available { get; set; }

        // Propriété de clé étrangère
        //plusieurs produits peuvent etre associé à une seule entreprise => relation Many-To-One
        [ForeignKey("CompanyId_User")]
        public int CompanyId_User { get; set; }
        public Company Company { get; set; }

        //public List<Carts> Carts { get; set; }

        public List<CartProduct> CartProducts { get; set; } = new List<CartProduct>();
    }
}
