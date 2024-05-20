using System.ComponentModel.DataAnnotations;

namespace DasherAPI.Modele
{
    public class Address
    {
        [Key]

        public int Id_Address { get; set; }
        public string Street { get; set; }
        public string City { get; set; }
        public string District { get; set; }
        public string Postal_Code { get; set; }
        public string Country { get; set; }

        // Propriété de clé étrangère
        public int Id_User { get; set; }
        public User User { get; set; }
        //public virtual User User { get; set; }

    }
}
