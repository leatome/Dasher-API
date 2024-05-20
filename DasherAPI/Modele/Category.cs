using System.ComponentModel.DataAnnotations;

namespace DasherAPI.Modele
{
    public class Category
    {
        [Key]

        public int Id_Category { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }

        // Propriété de clé étrangère
        public int Id_Video { get; set; }
        public Video Video { get; set; }

        public int Id_Live { get; set; }
        public Live Live { get; set; }

        //public ICollection<Video> Videos { get; set; }
        //public ICollection<Live> Lives { get; set; }
    }
}
