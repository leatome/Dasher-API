using System.ComponentModel.DataAnnotations.Schema;

namespace DasherAPI.Modele
{
    public class Video_report
    {
        public int Id_Video_report { get; set; }
        public int Nb_report { get; set; }

        // Propriété de clé étrangère
        public int Id_Video { get; set; }
        public virtual Video Video { get; set; }
        public int Id_User { get; set; }
        public virtual User User { get; set; }
    }
}
