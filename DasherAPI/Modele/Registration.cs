using System.ComponentModel.DataAnnotations;

namespace DasherAPI.Modele
{
    public class Registration
    {
        [Key]

        public int Id_Registration { get; set; }

        // Propriété de clé étrangère
        public int Id_Video { get; set; }
        //public virtual Video Video { get; set; }
        public Video Video { get; set; }

        public int Id_User { get; set; }
        //public virtual User User { get; set; }
        public User User { get; set; }
    }
}
