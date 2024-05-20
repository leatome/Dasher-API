using System.ComponentModel.DataAnnotations;

namespace DasherAPI.Modele
{
    public class Transaction
    {
        [Key]

        public int Id_Transaction { get; set; }
        public decimal Rising { get; set; }
        public DateTime Date_of_transaction { get; set; }
        public string Status_Transaction { get; set; }

        // Propriété de clé étrangère
        public int Id_User { get; set; }
        //public virtual User User { get; set; }
        public User User { get; set; }

        public int Id_Product { get; set; }
        //public virtual Product Product { get; set; }
        public Product Product { get; set; }
    }
}
