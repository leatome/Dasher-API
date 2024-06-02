namespace DasherAPI.Modele
{
    public class Customer : User
    {
        public string Pseudo { get; set; }

        public Customer() 
        {
            this.Role = "Utilisateur";
        }

        public Customer(int Id_User, string Pseudo, string Name, string Password, string Number, string Email, DateTimeOffset Birthday, string Photo) : base(Id_User, Name, Password, Number, Email, Birthday, Photo, "Utilisateur")
        {
            this.Pseudo = Pseudo;
        }
    }
}
