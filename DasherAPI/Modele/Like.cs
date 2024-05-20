using System.ComponentModel.DataAnnotations.Schema;

namespace DasherAPI.Modele
{
    public class Like
    {
        public int Id_Like { get; set; }
        public DateTime Date { get; set; }

        // Propriété de clé étrangère
        public int Id_Video { get; set; }
        public virtual Video Video { get; set; }
        public int Id_User { get; set; }
        public virtual User User { get; set; }
    }
}
