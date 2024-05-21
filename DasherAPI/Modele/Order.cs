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

        public int Id_Address { get; set; }
        //public Address Address { get; set; }

        // Propriété de clé étrangère
        /*public int Id_User { get; set; }
        public virtual User User { get; set; }
        public int Id_Company { get; set; }
        public virtual Company Company { get; set; }
        public virtual ICollection<Transaction> Transactions { get; set; }*/

        public int Id_User { get; set; }
        //public User User { get; set; }
        public int Id_Company { get; set; }
        //public Company Company { get; set; }
        public int Id_Carts { get; set; }

    }
}
