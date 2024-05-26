using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DasherAPI.Modele
{
    public class Registration
    {
        [Key]

        public int Id_Registration { get; set; }

        // Propriété de clé étrangère
        [ForeignKey("VideoId_Video")]
        public int VideoId_Video { get; set; }
        public Video Video { get; set; }

        [ForeignKey("UserId_User")]
        public int UserId_User { get; set; }
        public User User { get; set; }
    }
}
