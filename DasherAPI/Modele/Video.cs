using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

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
        //plusieurs vidéos peuvent etre associée à une seule entreprise => relation Many-To-One
        [ForeignKey("CompanyId_User")]
        public int CompanyId_User { get; set; }
        public Company Company { get; set; }

        [ForeignKey("CategoryId_Category")]
        public int CategoryId_Category { get; set; }
        public Category Category { get; set; }

        // Une video peut avoir plusieurs liké => relation Many-to-One 
        public List<Like> Likes { get; set; } = new List<Like>();

        //Une video peut avoir plusieurs enregistré => relation Many-to-One 
        public List<Registration> Registrations { get; set; } = new List<Registration>();
    }
}
