namespace DasherAPI.Modele
{
    public class Customer : User
    {
        public string Pseudo { get; set; }

        public Customer() { }

        public Customer(int Id_User, string Pseudo, string Name, string Password, string Number, string Email, DateTimeOffset Birthday, string Photo, string Role, int AddressId_Address) : base(Id_User, Name, Password, Number, Email, Birthday, Photo, Role, AddressId_Address)
        {
            this.Pseudo = Pseudo;
        }
    }
}
