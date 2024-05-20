using System.ComponentModel.DataAnnotations.Schema;

namespace DasherAPI.Modele
{
    public class Video
    {
        public int Id_Video { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Url { get; set; }
        public DateTime Publication_Date { get; set; }
        public string Number_Of_Views { get; set; }

        // Propriété de clé étrangère
        public int Id_User { get; set; }
        public virtual User User { get; set; }
        public virtual ICollection<Comment> Comments { get; set; }
        public virtual ICollection<Like> Likes { get; set; }
        public virtual ICollection<Video_report> VideoReports { get; set; }
        public virtual ICollection<Registration> Registrations { get; set; }
    }
}
