using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace DasherAPI.Modele
{
    public class User
    {
        [Key]

        public int Id_User { get; set; }
        public string Name { get; set; }
        public string Pseudo { get; set; }
        public string Password { get; set; }
        public string Number { get; set; } //string pour inclure les 0
        public string Email { get; set; }
        public DateTimeOffset? Birthday { get; set; }
        public string Photo { get; set; }
        public string Role { get; set; }

        // Propriété de clé étrangère
        //public int Id_Follower { get; set; }
        //public Follower Follower { get; set; }

        /*public Address Address { get; set; }
        public ICollection<Wallet> Wallets { get; set; }
        public ICollection<Video> Videos { get; set; }
        public ICollection<Comment> Comments { get; set; }
        public ICollection<Like> Likes { get; set; }
        public ICollection<Carts> Carts { get; set; }
        public ICollection<Order> Orders { get; set; }
        public ICollection<Transaction> Transactions { get; set; }
        public ICollection<Conversation> Conversations { get; set; }
        public ICollection<Notification> Notifications { get; set; }
        public ICollection<Registration> Registrations { get; set; }
        public ICollection<Account_report> AccountReports { get; set; }
        public ICollection<Live> Lives { get; set; }
        public ICollection<Gift> Gifts { get; set; }
        */
    }
}
