using System.ComponentModel.DataAnnotations;

namespace DasherAPI.Modele
{
    public class Company : User
    {
        public string Description { get; set; }
        public string Kbis { get; set; }

        // Propriété de clé étrangère
        //Pour la navigation
        public List<Product>? Products = new List<Product>();
        public List<Video>? Videos = new List<Video>();
        public List<Follower>? Followers { get; set; } = new List<Follower>();

        public Company() 
        {
            this.Role = "Entreprise";
        }

        public Company(int Id_User, string Name, string Password, string Number, string Email, DateTimeOffset? Birthday, string Photo, int AddressId_Address, string Description, string Kbis) : base(Id_User, Name, Password, Number, Email, Birthday, Photo, "Entreprise", AddressId_Address)
        {
            this.Description = Description;
            this.Kbis = Kbis;
        }
    }
}
