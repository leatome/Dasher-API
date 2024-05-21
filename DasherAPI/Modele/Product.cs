using System.ComponentModel.DataAnnotations;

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
        /*public int Id_Company { get; set; }
        public virtual Company Company { get; set; }
        public virtual ICollection<Carts> Carts { get; set; }
        public virtual ICollection<Order> Orders { get; set; }
        public virtual ICollection<Transaction> Transactions { get; set; }*/

        public int Id_Company { get; set; }
        //public Company Company { get; set; }
        public int Id_Video { get; set; }

    }
}
