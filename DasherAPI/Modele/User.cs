using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DasherAPI.Modele
{
    public class User
    {
        public int Id_User { get; set; }
        public string Name { get; set; }
        public string Pseudo { get; set; }
        public string Password { get; set; }
        public int Number { get; set; }
        public string Email { get; set; }
        public DateTime Birthday { get; set; }
        public string Photo { get; set; }
        public string Role { get; set; }

        // Propriété de clé étrangère
        //public string Id_Follower { get; set; }
        //public Follower Follower { get; set; }

        public virtual Address Address { get; set; }
        public virtual ICollection<Wallet> Wallets { get; set; }
        public virtual ICollection<Video> Videos { get; set; }
        public virtual ICollection<Comment> Comments { get; set; }
        public virtual ICollection<Like> Likes { get; set; }
        public virtual ICollection<Carts> Carts { get; set; }
        public virtual ICollection<Order> Orders { get; set; }
        public virtual ICollection<Transaction> Transactions { get; set; }
        public virtual ICollection<Conversation> Conversations { get; set; }
        public virtual ICollection<Notification> Notifications { get; set; }
        public virtual ICollection<Registration> Registrations { get; set; }
        public virtual ICollection<Account_report> AccountReports { get; set; }
        public virtual ICollection<Live> Lives { get; set; }
        public virtual ICollection<Gift> Gifts { get; set; }
    }
}
