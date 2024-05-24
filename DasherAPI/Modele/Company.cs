using System.ComponentModel.DataAnnotations;

namespace DasherAPI.Modele
{
    public class Company
    {
        [Key]

        public int Id_Company { get; set; }
        public string Name { get; set; } 
        public string Description { get; set; }
        public string Kbis { get; set; }

        // Propriété de clé étrangère
        public int Id_Address { get; set; }
        //public Address Address { get; set; }

        public int Id_User { get; set; } //pas besoin de le relier a un user vu que c une entreprise, nn?
        //public User User { get; set; }

        /*
        public int AddressId { get; set; }
        public virtual Address Address { get; set; }*/
        
        /*public ICollection<Product> Products { get; set; }
        public ICollection<Order> Orders { get; set; }
        public ICollection<Conversation> Conversations { get; set; }
        public ICollection<Gift> Gifts { get; set; }*/
    }
}
