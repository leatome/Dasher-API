using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DasherAPI.Modele
{
    public class Account_report
    {
        [Key]

        public int Id_Account_report { get; set; } 
        public int Nb_Report { get; set; }

        // Propriété de clé étrangère
        public int Id_User { get; set; } //user reporté
        //public virtual User User { get; set; }
        public User User { get; set; }
    }
}
