using System.ComponentModel.DataAnnotations;

namespace DasherAPI.Modele
{
    public class Notification
    {
        [Key]

        public int Id_Notification { get; set; }
        public string Contents { get; set; }

        // Propriété de clé étrangère
        public int Id_User { get; set; }
        //public virtual User User { get; set; }
        public User User { get; set; }
    }
}
