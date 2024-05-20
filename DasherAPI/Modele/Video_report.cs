using System.ComponentModel.DataAnnotations;

namespace DasherAPI.Modele
{
    public class Video_report
    {
        [Key]

        public int Id_video_report { get; set; }
        public int Nb_report { get; set; }

        // Propriété de clé étrangère
        public int Id_Video { get; set; } //video reportée
        //public virtual Video Video { get; set; }
        public Video Video { get; set; }

        //public int Id_User { get; set; } //pas besoin vu que la video est déjà liée à un user
        //public virtual User User { get; set; }
        //public User User { get; set; }
    }
}
