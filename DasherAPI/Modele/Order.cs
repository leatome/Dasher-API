using System.ComponentModel.DataAnnotations;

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
        public Address Address { get; set; }

        // un utilisateur peut passer plusieurs commandes => relation Many-To-One
        public User User { get; set; }

        // une commande est associée à un seul panier => relation One-To-One
        public Carts Carts { get; set; }

    }
}
