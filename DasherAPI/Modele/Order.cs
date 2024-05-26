using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DasherAPI.Modele
{
    public class Order
    {
        [Key]

        public int Id_Order { get; set; }
        public DateTimeOffset? Date { get; set; }
        public decimal Amount { get; set; }
        public string Status_order { get; set; }
        public string Payment_Method { get; set; }

        // Propriété de clé étrangère
        // une commande est associée à une seule adresse => relation One-To-One
        [ForeignKey("AddressId_Address")]
        public int AddressId_Address { get; set; }
        public Address Address { get; set; }

        // un utilisateur peut passer plusieurs commandes => relation Many-To-One
        [ForeignKey("UserId_User")]
        public int UserId_User { get; set; }
        public User User { get; set; }

        // une commande est associée à un seul panier => relation One-To-One
        [ForeignKey("CartsId_Cart")]
        public int CartsId_Cart { get; set; }
        public Carts Carts { get; set; }

    }
}
