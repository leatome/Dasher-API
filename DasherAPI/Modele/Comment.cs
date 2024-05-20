using System.ComponentModel.DataAnnotations.Schema;

namespace DasherAPI.Modele
{
    public class Comment
    {
        public int Id_Comment { get; set; }
        public DateTime Publication_Date { get; set; }
        public string Contents {  get; set; }

        // Propriété de clé étrangère
        public int Id_Video { get; set; }
        public virtual Video Video { get; set; }
        public int Id_User { get; set; }
        public virtual User User { get; set; }
    }
}
