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
        // une catégorie peut avoir plusieurs vidéos => relation One-To-Many
        public List<Video> Videos { get; set; }
    }
}
