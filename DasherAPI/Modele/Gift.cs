using Microsoft.AspNetCore.Components.Web.Virtualization;
using System.ComponentModel.DataAnnotations;

namespace DasherAPI.Modele
{
    public class Gift
    {
        [Key]

        public int Id_Gift { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string Img { get; set; }
        public string Type { get; set; }
        public DateTime Date { get; set; }

        // Propriété de clé étrangère
        public int Id_User { get; set; }
        //public virtual User User { get; set; }
        public User User { get; set; }

        //public int Id_Live { get; set; }
        //public virtual Live Live { get; set; }
        //public Live Live { get; set; }

        public int Id_Company { get; set; }
        //public virtual Company Company { get; set; }
        public Company Company { get; set; }
    }
}
