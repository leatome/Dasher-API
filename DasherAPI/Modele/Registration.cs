using System.ComponentModel.DataAnnotations.Schema;

namespace DasherAPI.Modele
{
    public class Registration
    {
        public int Id_Registration { get; set; }

        // Propriété de clé étrangère
        public int Id_Video { get; set; }
        public virtual Video Video { get; set; }
        public int Id_User { get; set; }
        public virtual User User { get; set; }
    }
}
