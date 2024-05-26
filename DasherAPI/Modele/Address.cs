using System.ComponentModel.DataAnnotations;

namespace DasherAPI.Modele
{
    public class Address
    {
        [Key]

        public int Id_Address { get; set; }
        public string Street { get; set; }
        public string City { get; set; }
        public string Postal_Code { get; set; }
        public string Country { get; set; }

        // Propriété de clé étrangère
        // une adresse peut etre associe a plusieurs utilisateurs => Many-To-Many
        public List<User> Users { get; set; }
    }
}
