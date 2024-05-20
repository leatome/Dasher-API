using System.ComponentModel.DataAnnotations.Schema;

namespace DasherAPI.Modele
{
    public class Carts
    {
        public int Id_Cart { get; set; }
        public int Quantity { get; set; }

        // Propriété de clé étrangère
        public int Id_User { get; set; }
        public virtual User User { get; set; }
        public int Id_Product { get; set; }
        public virtual Product Product { get; set; }
    }
}
