using System.ComponentModel.DataAnnotations;

namespace DasherAPI.Modele
{
    public class Live
    {
        [Key]

        public int Id_Live { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime? Date_Start { get; set; }
        public DateTime? Date_End { get; set; }
        public int Number_Of_Views { get; set; }

        // Propriété de clé étrangère
        //public int Id_User { get; set; } //id_comapny plutot nn? 
        //public User User { get; set; }

        public int Id_Company { get; set; } //company qui a commencer le live
        //public Company Company { get; set; }

        //public int Id_Gift { get; set; }
        //public Gift Gift { get; set; }

        /* public int Id_User { get; set; }
         public virtual User User { get; set; }
         public ICollection<Gift> Gifts { get; set; }*/
    }
}
