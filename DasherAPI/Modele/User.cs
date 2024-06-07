using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Xml.Linq;

namespace DasherAPI.Modele
{
    public abstract class User
    {
        [Key]

        public int Id_User { get; set; }
        public string Name { get; set; }
        public string Password { get; set; }
        public string Number { get; set; } //string pour inclure les 0
        public string Email { get; set; }
        public DateTimeOffset? Birthday { get; set; }
        public string Photo { get; set; }
        public string Role { get; set; }

        // Propriété de clé étrangère
        //un utilisateur peut avoir un adresse enregistré seulement => relation One-To-Many
        [ForeignKey("AddressId_Address")]
        public int? AddressId_Address { get; set; }
        public Address? Address { get; set; }

        //pour la navigation
        public List<Order>? Orders = new List<Order>();
        public List<Wallet>? Wallets = new List<Wallet>();
        public List<Like>? Likes { get; set; } = new List<Like>();
        public List<Dislike>? Dislikes { get; set; } = new List<Dislike>();
        public List<Registration>? Registrations { get; set; } = new List<Registration>();

        //Constructeur
        public User(int Id_User, string Name, string Password, string Number, string Email, DateTimeOffset? Birthday, string Photo, string Role, int AddressId_Address)
        {
            this.Id_User = Id_User;
            this.Name = Name;
            this.Password = Password;
            this.Number = Number;
            this.Email = Email;
            this.Birthday = Birthday;
            this.Photo = Photo;
            this.Role = Role;
            this.AddressId_Address = AddressId_Address;
        }

        public User() { }
    }
}
