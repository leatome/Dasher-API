using System.ComponentModel.DataAnnotations;

namespace DasherAPI.Modele
{
    public class Conversation
    {
        [Key]

        public int Id_Conversation { get; set; }
        public string Status_Conversation { get; set; }
        public DateTime Date_Start { get; set; }

        // Propriété de clé étrangère
        public int Id_Company { get; set; }
        //public virtual Company Company { get; set; }
        public Company Company { get; set; }

        public int Id_User { get; set; }
        //public virtual User User { get; set; }
        public User User { get; set; }

    }
}
