using System.ComponentModel.DataAnnotations.Schema;

namespace DasherAPI.Modele
{
    public class Notification
    {
        public int Id_Notification { get; set; }
        public int Contents { get; set; }

        // Propriété de clé étrangère
        public int Id_User { get; set; }
        public virtual User User { get; set; }
    }
}
