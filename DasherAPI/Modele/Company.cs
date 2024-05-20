using System.ComponentModel.DataAnnotations.Schema;

namespace DasherAPI.Modele
{
    public class Company
    {
        public int Id_Company { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }

        // Propriété de clé étrangère
        /*public int Id_Address { get; set; }
        public Address Address { get; set; }
        public int Id_User { get; set; }
        public User User { get; set; }*/
        public int AddressId { get; set; }
        public virtual Address Address { get; set; }
        public virtual ICollection<Product> Products { get; set; }
        public virtual ICollection<Order> Orders { get; set; }
        public virtual ICollection<Conversation> Conversations { get; set; }
        public virtual ICollection<Gift> Gifts { get; set; }
    }
}
