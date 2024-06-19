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
        public int Likes { get; set; }
        public int Dislikes { get; set; }
        public int Sold { get; set; }
        public List<Video> Videos { get; set; } // Assuming a product can have multiple videos
        // Propriété de clé étrangère
        //plusieurs produits peuvent etre associé à une seule entreprise => relation Many-To-One
        [ForeignKey("CompanyId_User")]
        public int CompanyId_User { get; set; }
        public Company Company { get; set; }

        
    }
}
