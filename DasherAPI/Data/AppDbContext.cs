using DasherAPI.Modele;
using Microsoft.EntityFrameworkCore;
using System;
using System.Net;
using static System.Net.WebRequestMethods;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace DasherAPI.Data
{
    public class AppDbContext : DbContext
    {
        protected readonly IConfiguration Configuration;

        public AppDbContext(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseNpgsql(Configuration.GetConnectionString("DasherDB"));
        }

        //Table
        public DbSet<Account_report> Account_reports { get; set; }
        public DbSet<Address> Address { get; set; }
        public DbSet<Carts> Carts { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Comment> Comments { get; set; }
        public DbSet<Company> Companies { get; set; }
        public DbSet<Conversation> Conversations { get; set; }
        public DbSet<Follower> Followers { get; set; }
        public DbSet<Gift> Gifts { get; set; }
        public DbSet<Like> Likes { get; set; }
        public DbSet<Live> Lives { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Registration> Registrations { get; set; }
        public DbSet<Transaction> Transactions { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Video> Videos { get; set; }
        public DbSet<Video_report> Video_reports { get; set; }
        public DbSet<Wallet> Wallets { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Peuplement des données
            modelBuilder.Entity<User>().HasData(
                new User { Id_User = 1, Name = "Loyal-ZD", Pseudo = "Loyal", Password = "123", Number = "0900000000", Email = "user1@example.com", Birthday = new DateTimeOffset(new DateTime(2024, 5, 20), TimeSpan.Zero), Photo = "user1.png", Role = "Entreprise" },
                new User { Id_User = 2, Name = "Paris Duck Store", Pseudo = "Duck Store", Password = "1234", Number = "0611111111", Email = "user2@example.com", Birthday = new DateTimeOffset(new DateTime(2024, 5, 20), TimeSpan.Zero), Photo = "user2.png", Role = "Entreprise" },
                new User { Id_User = 3, Name = "Gbezenou Ange Eleonore Rebecca", Pseudo = "Ange", Password = "12345", Number = "0122222222", Email = "user3@example.com", Birthday = new DateTimeOffset(new DateTime(2024, 5, 20), TimeSpan.Zero), Photo = "user3.png", Role = "Entreprise" },
                new User { Id_User = 4, Name = "Baboye", Pseudo = "Baba", Password = "123456", Number = "0123456789", Email = "user4@example.com", Birthday = new DateTimeOffset(new DateTime(2024, 5, 20), TimeSpan.Zero), Photo = "user4.png", Role = "Utilisateur" },
                new User { Id_User = 5, Name = "Admin", Pseudo = "Admin", Password = "1234567", Number = "0122222222", Email = "admin@example.com", Birthday = new DateTimeOffset(new DateTime(2024, 5, 20), TimeSpan.Zero), Photo = "admin.png", Role = "Admin" }
            );

            modelBuilder.Entity<Account_report>().HasData(
                new Account_report { Id_Account_report = 1, Nb_Report = 10, Id_User = 1 },
                new Account_report { Id_Account_report = 2, Nb_Report = 2, Id_User = 2 }
            );

            modelBuilder.Entity<Address>().HasData(
                new Address { Id_Address = 1, Street = "3 rue de la Haie Coq", City = "Aubervilliers", Postal_Code = "93300", Country = "France", Id_User = 1},
                new Address { Id_Address = 2, Street = "6 Rue Yvonne le Tac", City = "Paris", Postal_Code = "75003", Country = "France", Id_User = 2 },
                new Address { Id_Address = 3, Street = "74 bis Av. Maurice Thorez", City = "Ivry-sur-Seine", Postal_Code = "94200", Country = "France", Id_User = 1 }
            );

            modelBuilder.Entity<Carts>().HasData(
                new Carts { Id_Cart = 1, Quantity = 5, Id_Product = 1, Id_User = 1 },
                new Carts { Id_Cart = 2, Quantity = 1, Id_Product = 1, Id_User = 1 },
                new Carts { Id_Cart = 3, Quantity = 10, Id_Product = 2, Id_User = 2 }
            );

            modelBuilder.Entity<Category>().HasData(
                new Category { Id_Category = 1, Name = "Vêtement homme", Description = "T-shirt, pull, short, jean..." },
                new Category { Id_Category = 2, Name = "Vêtement femme", Description = "T-shirt, pull, short, jean, robe..." },
                new Category { Id_Category = 3, Name = "Sport", Description = "Altère, corde à sauter, ballon..." },
                new Category { Id_Category = 4, Name = "Technologie", Description = "Aspirateur, câble/chargeur, souris, manette..." },
                new Category { Id_Category = 5, Name = "Maison", Description = "Vase, led, fleur, cadre..." },
                new Category { Id_Category = 6, Name = "Maquillage", Description = "Far à paupière, rouge a lèvre, mascarat..." },
                new Category { Id_Category = 7, Name = "Perruque", Description = "Mèche, extensions, lisse, bouclées..." },
                new Category { Id_Category = 8, Name = "Accessoires", Description = "Lunette, élastique, barrettes, casquette, bijoux..." },
                new Category { Id_Category = 9, Name = "Cosplay", Description = "Anime, européens, asiatique, américain..." },
                new Category { Id_Category = 10, Name = "Jouet", Description = "Bébé, enfant, chien, chat..." }
            );

            modelBuilder.Entity<Comment>().HasData(
                new Comment { Id_Comment = 1, Publication_Date = new DateTimeOffset(new DateTime(2024, 5, 20), TimeSpan.Zero), Contents = "Excellent !!", Id_Video = 1, Id_User = 1},
                new Comment { Id_Comment = 2, Publication_Date = new DateTimeOffset(new DateTime(2024, 5, 20), TimeSpan.Zero), Contents = "Je vais commander tout de suite", Id_Video = 1, Id_User = 2 },
                new Comment {Id_Comment = 3, Publication_Date = new DateTimeOffset(new DateTime(2024, 5, 20), TimeSpan.Zero), Contents = "Très utile dans la vie quotidienne, je le recommande", Id_Video = 2, Id_User = 2 }
            );

            modelBuilder.Entity<Company>().HasData(
                new Company { Id_Company = 1, Name = "Loyal-ZD", Description = "Boutique de grossistes", Id_Address = 1, Id_User = 1 },
                new Company { Id_Company = 2, Name = "Paris Duck Store", Description = "Boutique de canard", Id_Address = 2, Id_User = 2 },
                new Company {Id_Company = 3, Name = "Gbezenou Ange Eleonore Rebecca", Description = "Influenceuse de renommé", Id_Address = 3, Id_User = 3 }
            );

            modelBuilder.Entity<Conversation>().HasData(
                new Conversation { Id_Conversation = 1, Contents = "Bonjour, je suis très intéressé par ce produit. Pouvez-vous me donner les dimensions?", Date_Start = new DateTimeOffset(new DateTime(2024, 5, 20), TimeSpan.Zero), Id_User = 1, Id_Company = 3 },
                new Conversation { Id_Conversation = 2, Contents = "Bonjour, vous pouvez voir les dimensions dans les commentaires de la vidéo.", Date_Start = new DateTimeOffset(new DateTime(2024, 5, 20), TimeSpan.Zero), Id_User = 1, Id_Company = 3 },
                new Conversation { Id_Conversation = 3, Contents = "Bonjour", Date_Start = new DateTimeOffset(new DateTime(2024, 5, 20), TimeSpan.Zero), Id_User = 2 }
            );

            modelBuilder.Entity<Follower>().HasData(
                new Follower { Id_Follower = 1, Id_User = 2 },
                new Follower { Id_Follower = 3, Id_User = 2 },
                new Follower { Id_Follower = 2, Id_User = 1 }
            );

            modelBuilder.Entity<Gift>().HasData(
                new Gift { Id_Gift = 1, Name = "Sucette", Price = 4.99m, Img = "sucette.png", Type = "idk", Date = new DateTimeOffset(new DateTime(2024, 5, 20), TimeSpan.Zero), Id_User = 1, Id_Live = 1},
                new Gift { Id_Gift = 2, Name = "Coeur", Price = 2.99m, Img = "coeur.png", Type = "idk", Date = new DateTimeOffset(new DateTime(2024, 5, 20), TimeSpan.Zero), Id_User = 2, Id_Live = 2},
                new Gift { Id_Gift = 3, Name = "Etoile", Price = 1.99m, Img = "etoile.png", Type = "idk", Date = new DateTimeOffset(new DateTime(2024, 5, 20), TimeSpan.Zero), Id_User = 3 , Id_Live = 2 }
            );

            modelBuilder.Entity<Like>().HasData(
                new Like { Id_Like = 1, Id_Video = 1, Id_User = 2 },
                new Like { Id_Like = 2, Id_Video = 2, Id_User = 3 },
                new Like { Id_Like = 3, Id_Video = 3, Id_User = 3 }
            );

            modelBuilder.Entity<Live>().HasData(
                new Live { Id_Live = 1, Title = "Maquillage", Description = "Vente de maquillage", Number_Of_Views = 20, Id_Company = 1 },
                new Live { Id_Live = 2, Title = "Maison", Description = "Vente de produits de maison ", Number_Of_Views = 150, Id_Company = 3 }
            );

            modelBuilder.Entity<Notification>().HasData(
                new Notification { Id_Notification = 1, Contents = "Vous avez une nouvelle commande", Id_User = 3 },
                new Notification { Id_Notification = 2, Contents = "Ajoutez votre adresse", Id_User = 2 },
                new Notification { Id_Notification = 3, Contents = "Squeezie a sorti une nouvelle vidéo", Id_User = 2 }
            );

            modelBuilder.Entity<Order>().HasData(
                new Order { Id_Order = 1, Date = new DateTimeOffset(new DateTime(2024, 5, 20), TimeSpan.Zero), Amount = 20.94m, Status_order = "En cours", Payment_Method = "CB", Id_Address = 1, Id_User = 1, Id_Company = 3 },
                new Order { Id_Order = 2, Date = new DateTimeOffset(new DateTime(2024, 5, 20), TimeSpan.Zero), Amount = 12.48m, Status_order = "En livraison", Payment_Method = "CB", Id_Address = 2, Id_User = 2, Id_Company = 3 },
                new Order { Id_Order = 3, Date = new DateTimeOffset(new DateTime(2024, 5, 20), TimeSpan.Zero), Amount = 50.12m, Status_order = "Terminé", Payment_Method = "CB", Id_Address = 3 , Id_User = 3, Id_Company = 1 }
            );

            modelBuilder.Entity<Product>().HasData(
                new Product { Id_Product = 1, Name = "Rouge a lèvre", Description = "Couleur rouge", Price = 5.49m, Stock_Available = 20, Id_Company = 3 },
                new Product { Id_Product = 2, Name = "Lampe canard", Description = "20cm", Price = 25.99m, Stock_Available = 10, Id_Company = 2 },
                new Product { Id_Product = 3, Name = "Chargeur", Description = "Iphone, 2m", Price = 9.99m, Stock_Available = 15, Id_Company = 3 }
            );

            modelBuilder.Entity<Registration>().HasData(
                new Registration { Id_Registration = 1, Id_Video = 1, Id_User = 1 },
                new Registration { Id_Registration = 2, Id_Video = 2, Id_User = 1 },
                new Registration { Id_Registration = 3, Id_Video = 3, Id_User = 2 }
            );

            /*modelBuilder.Entity<Transaction>().HasData(
                new Transaction { Id_Transaction = 1, UserName = "admin", Email = "admin@example.com" },
                new Transaction { Id_Transaction = 2, UserName = "user1", Email = "user1@example.com" },
                new Transaction { Id_Transaction = 3, UserName = "user2", Email = "user2@example.com" }
            );*/

            modelBuilder.Entity<Video>().HasData(
                new Video { Id_Video = 1, Title = "DBD", Description = "Bon jeu", Url = "https://youtube.com/shorts/tLIiP7bBPR4?si=9-105FnFswVZJVG5", Publication_Date = new DateTimeOffset(new DateTime(2024, 5, 20), TimeSpan.Zero), Number_Of_Views = 245, Number_Of_Likes = 25, Number_Of_Registration = 11, Id_User = 2 },
                new Video { Id_Video = 2, Title = "Gauffre", Description = "Bientot en rupture de stock", Url = "https://youtube.com/shorts/SAq-EKGDOSA?si=eQpfynYpcTvML9vX", Publication_Date = new DateTimeOffset(new DateTime(2024, 5, 20), TimeSpan.Zero), Number_Of_Views = 552, Number_Of_Likes = 46, Number_Of_Registration = 27, Id_User = 1  },
                new Video { Id_Video = 3, Title = "Nouilles instantanée", Description = "Marque NongShim", Url = "https://youtube.com/shorts/Q3Qei5-UOps?si=eJT-zoA-YKPUSQAY", Publication_Date = new DateTimeOffset(new DateTime(2024, 5, 20), TimeSpan.Zero), Number_Of_Views = 1096, Number_Of_Likes = 577, Number_Of_Registration = 656, Id_User = 3 }
            );

            modelBuilder.Entity<Video_report>().HasData(
                new Video_report { Id_video_report = 1, Nb_report = 2, Id_Video = 1 },
                new Video_report { Id_video_report = 2, Nb_report = 7, Id_Video = 2 },
                new Video_report { Id_video_report = 3, Nb_report = 14, Id_Video = 3 }
            );

            modelBuilder.Entity<Wallet>().HasData(
                new Wallet { Id_Wallet = 1, Name = "Loyal-ZD", Rib = "FR 0261 8544 2149 1220 1569", Id_User = 1  },
                new Wallet { Id_Wallet = 2, Name = "Duck Store", Rib = "FR 0261 8544 2149 1220 1569", Id_User = 2 },
                new Wallet { Id_Wallet = 3, Name = "Ange", Rib = "FR 0261 8544 2149 1220 1569", Num_Wallet = "3000 3000 3000 3000", Expiration_date = new DateTimeOffset(new DateTime(2024, 5, 20), TimeSpan.Zero), Cvc = 123, Id_User = 3 },
                new Wallet { Id_Wallet = 4, Name = "Baboye", Num_Wallet = "4000 4000 4000 4000", Expiration_date = new DateTimeOffset(new DateTime(2024, 5, 20), TimeSpan.Zero), Cvc = 124, Id_User = 4 }
            );
        }
    }
}
