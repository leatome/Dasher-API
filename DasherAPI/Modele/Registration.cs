using System.ComponentModel.DataAnnotations;

namespace DasherAPI.Modele
{
    public class Registration
    {
        [Key]

        public int Id_Registration { get; set; }

        // Propriété de clé étrangère
        public Video Video { get; set; }
        public User User { get; set; }
    }
}
