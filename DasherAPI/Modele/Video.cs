using System.ComponentModel.DataAnnotations;

namespace DasherAPI.Modele
{
    public class Video
    {
        [Key]

        public int Id_Video { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Url { get; set; }
        public DateTimeOffset? Publication_Date { get; set; }
        public int Number_Of_Views { get; set; }
        public int Number_Of_Likes { get; set; }
        public int Number_Of_Registration { get; set; }

        // Propriété de clé étrangère
        /* public int Id_User { get; set; }
         public virtual User User { get; set; }
         public ICollection<Comment> Comments { get; set; }
         public ICollection<Like> Likes { get; set;lien  }
         public ICollection<Video_report> VideoReports { get; set; }
         public ICollection<Registration> Registrations { get; set; }*/

        public int Id_Company { get; set; }
        //public User User { get; set; }
    }
}
