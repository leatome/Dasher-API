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
        public DbSet<Address> Address { get; set; }
        public DbSet<CartProduct> CartProducts { get; set; }
        public DbSet<Carts> Carts { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Comment> Comments { get; set; }
        public DbSet<Company> Companies { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Dislike> Dislikes { get; set; }
        public DbSet<Follower> Followers { get; set; }
        public DbSet<Like> Likes { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Registration> Registrations { get; set; }
        public DbSet<Token> Tokens { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Video> Videos { get; set; }
        public DbSet<Wallet> Wallets { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Peuplement des données
            modelBuilder.Entity<Address>().HasData(
                new Address { Id_Address = 1, Street = "3 rue de la Haie Coq", City = "Aubervilliers", Postal_Code = "93300", Country = "France" },
                new Address { Id_Address = 2, Street = "6 Rue Yvonne le Tac", City = "Paris", Postal_Code = "75003", Country = "France" },
                new Address { Id_Address = 3, Street = "74 bis Av. Maurice Thorez", City = "Ivry-sur-Seine", Postal_Code = "94200", Country = "France" }
            );

            modelBuilder.Entity<Company>().HasData(
                new Company { Id_User = 1, Name = "Loyal-ZD", Password = "123", Number = "0900000000", Email = "user1@example.com", Birthday = new DateTimeOffset(new DateTime(2024, 5, 20)), Photo = "user1.png", Role = "Entreprise", AddressId_Address = 1, Description = "Boutique de grossistes", Kbis = "kbis3" },
                new Company { Id_User = 2, Name = "Paris Duck Store", Password = "1234", Number = "0611111111", Email = "user2@example.com", Birthday = new DateTimeOffset(new DateTime(2024, 5, 20)), Photo = "user2.png", Role = "Entreprise", AddressId_Address = 1, Description = "Boutique de canard", Kbis = "kbis3" },
                new Company { Id_User = 3, Name = "Gbezenou Ange Eleonore Rebecca", Password = "12345", Number = "0122222222", Email = "user3@example.com", Birthday = new DateTimeOffset(new DateTime(2024, 5, 20)), Photo = "user3.png", Role = "Influenceur", AddressId_Address = 1, Description = "Influenceuse de renommé", Kbis = "kbis3" }
            );

            modelBuilder.Entity<Customer>().HasData(
                new Customer { Id_User = 4, Name = "Baboye", Password = "123456", Number = "0123456789", Email = "user4@example.com", Birthday = new DateTimeOffset(new DateTime(2024, 5, 20)), Photo = "user4.png", Role = "Utilisateur", Pseudo = "Baba" },
                new Customer { Id_User = 5, Name = "Admin", Password = "1234567", Number = "0122222222", Email = "admin@example.com", Birthday = new DateTimeOffset(new DateTime(2024, 5, 20)), Photo = "admin.png", Role = "Admin", Pseudo = "Admin" }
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
                new Category { Id_Category = 10, Name = "Jouet", Description = "Bébé, enfant, chien, chat..." },
                new Category { Id_Category = 11, Name = "Jeux", Description = "Jeux vidéo, jeux de société..." },
                new Category { Id_Category = 12, Name = "Alimentaire", Description = "Dessert, plat, entrée, conserve..." },
                new Category { Id_Category = 13, Name = "Soin", Description = "Savon, gel douche, shampooing, savon pour chien/chat..." },
                new Category { Id_Category = 14, Name = "Chaussure", Description = "Basket, Talon, chaussons..." }

            );

            modelBuilder.Entity<Comment>().HasData(
                new Comment { Id_Comment = 1, Publication_Date = new DateTimeOffset(new DateTime(2024, 5, 20)), Contents = "Excellent !!", VideoId_Video = 1, UserId_User = 1},
                new Comment { Id_Comment = 2, Publication_Date = new DateTimeOffset(new DateTime(2024, 5, 20)), Contents = "Je vais commander tout de suite", VideoId_Video = 1, UserId_User = 2 },
                new Comment {Id_Comment = 3, Publication_Date = new DateTimeOffset(new DateTime(2024, 5, 20)), Contents = "Très utile dans la vie quotidienne, je le recommande", VideoId_Video = 2, UserId_User = 2 }
            );

            modelBuilder.Entity<Follower>().HasData(
                new Follower { Id_Follower = 1, UserId_User = 2, CompanyId_User = 1 },
                new Follower { Id_Follower = 3, UserId_User = 4, CompanyId_User = 2 },
                new Follower { Id_Follower = 2, UserId_User = 1, CompanyId_User = 3 }
            );

            modelBuilder.Entity<Like>().HasData(
                new Like { Id_Like = 1, VideoId_Video = 1, UserId_User = 2 },
                new Like { Id_Like = 2, VideoId_Video = 2, UserId_User = 3 },
                new Like { Id_Like = 3, VideoId_Video = 3, UserId_User = 3 }
            );

            modelBuilder.Entity<CartProduct>().HasData(
               new CartProduct { Id_CartProduct = 1, CartsId_Cart = 1, ProductId_Product = 1, Quantity = 5, Amount = 23.45m },
               new CartProduct { Id_CartProduct = 2, CartsId_Cart = 1, ProductId_Product = 2, Quantity = 2, Amount = 51.98m },
               new CartProduct { Id_CartProduct = 3, CartsId_Cart = 2, ProductId_Product = 3, Quantity = 7, Amount = 69.93m },
               new CartProduct { Id_CartProduct = 4, CartsId_Cart = 2, ProductId_Product = 1, Quantity = 1, Amount = 4.69m },
               new CartProduct { Id_CartProduct = 5, CartsId_Cart = 3, ProductId_Product = 2, Quantity = 10, Amount = 259.9m }
            );

            modelBuilder.Entity<Carts>().HasData(
                 new Carts { Id_Cart = 1, Total = 23.45m, UserId_User = 1 },
                 new Carts { Id_Cart = 2, Total = 51.98m, UserId_User = 1 },
                 new Carts { Id_Cart = 3, Total = 69.93m, UserId_User = 2 }
             );

            /* modelBuilder.Entity<Carts>().HasData(
                 new Carts { Id_Cart = 1, ProductId_Product = 1, Quantity = 5, Total = 23.45m, UserId_User = 1 },
                 new Carts { Id_Cart = 1, ProductId_Product = 2, Quantity = 2, Total = 51.98m, UserId_User = 1 },
                 new Carts { Id_Cart = 2, ProductId_Product = 3, Quantity = 7, Total = 69.93m, UserId_User = 2 },
                 new Carts { Id_Cart = 2, ProductId_Product = 1, Quantity = 1, Total = 4.69m, UserId_User = 2 },
                 new Carts { Id_Cart = 3, ProductId_Product = 2, Quantity = 10, Total = 259.9m, UserId_User = 3 }
             );*/

            modelBuilder.Entity<Order>().HasData(
                new Order { Id_Order = 1, Date = new DateTimeOffset(new DateTime(2024, 5, 20)), Total = 75.43m, Status_order = "En cours", Payment_Method = "CB", AddressId_Address = 1, UserId_User = 1, CartsId_Cart = 1 },
                new Order { Id_Order = 2, Date = new DateTimeOffset(new DateTime(2024, 5, 20)), Total = 74.62m, Status_order = "En livraison", Payment_Method = "CB", AddressId_Address = 2, UserId_User = 2, CartsId_Cart = 2 },
                new Order { Id_Order = 3, Date = new DateTimeOffset(new DateTime(2024, 5, 20)), Total = 259.9m, Status_order = "Terminé", Payment_Method = "CB", AddressId_Address = 3 , UserId_User = 3, CartsId_Cart = 3 }
            );

            modelBuilder.Entity<Product>().HasData(
                new Product { Id_Product = 1, Name = "Rouge a lèvre", Description = "Couleur rouge", Price = 5.49m, Stock_Available = 20, CompanyId_User = 3 },
                new Product { Id_Product = 2, Name = "Lampe canard", Description = "20cm", Price = 25.99m, Stock_Available = 10, CompanyId_User = 2 },
                new Product { Id_Product = 3, Name = "Chargeur", Description = "Iphone, 2m", Price = 9.99m, Stock_Available = 15, CompanyId_User = 3 }
            );

            modelBuilder.Entity<Registration>().HasData(
                new Registration { Id_Registration = 1, VideoId_Video = 1, UserId_User = 1 },
                new Registration { Id_Registration = 2, VideoId_Video = 2, UserId_User = 1 },
                new Registration { Id_Registration = 3, VideoId_Video = 3, UserId_User = 2 }
            );

            modelBuilder.Entity<Video>().HasData(
                new Video { Id_Video = 1, Title = "DBD", Description = "Bon jeu", Url = "https://youtube.com/shorts/tLIiP7bBPR4?si=9-105FnFswVZJVG5", Publication_Date = new DateTimeOffset(new DateTime(2024, 5, 20)), Number_Of_Views = 245, Number_Of_Likes = 25, Number_Of_Registration = 11, CompanyId_User = 2, CategoryId_Category = 11 },
                new Video { Id_Video = 2, Title = "Gauffre", Description = "Bientot en rupture de stock", Url = "https://youtube.com/shorts/SAq-EKGDOSA?si=eQpfynYpcTvML9vX", Publication_Date = new DateTimeOffset(new DateTime(2024, 5, 20)), Number_Of_Views = 552, Number_Of_Likes = 46, Number_Of_Registration = 27, CompanyId_User = 1, CategoryId_Category = 12 },
                new Video { Id_Video = 3, Title = "Nouilles instantanée", Description = "Marque NongShim", Url = "https://youtube.com/shorts/Q3Qei5-UOps?si=eJT-zoA-YKPUSQAY", Publication_Date = new DateTimeOffset(new DateTime(2024, 5, 20)), Number_Of_Views = 1096, Number_Of_Likes = 577, Number_Of_Registration = 656, CompanyId_User = 3, CategoryId_Category = 12 },
                new Video { Id_Video = 4, Title = "Chausson Piranha", Description = "Plante piranha de Mario", Url = "/Video/Video1.mp4", Publication_Date = new DateTimeOffset(new DateTime(2024, 5, 20)), Number_Of_Views = 454, Number_Of_Likes = 375, Number_Of_Registration = 40, CompanyId_User = 1, CategoryId_Category = 14 },
                new Video { Id_Video = 5, Title = "Savon pour chien", Description = "Savon ayant des effets demelant pour les chiens a poil long", Url = "/Video/Video2.mp4", Publication_Date = new DateTimeOffset(new DateTime(2024, 5, 20)), Number_Of_Views = 472, Number_Of_Likes = 358, Number_Of_Registration = 155, CompanyId_User = 2, CategoryId_Category = 13 },
                new Video { Id_Video = 6, Title = "Bougie jouet", Description = "Bougie d'anniversaire", Url = "/Video/Video3.mp4", Publication_Date = new DateTimeOffset(new DateTime(2024, 5, 20)), Number_Of_Views = 1567, Number_Of_Likes = 1297, Number_Of_Registration = 478, CompanyId_User = 3, CategoryId_Category = 10 }
            );

            modelBuilder.Entity<Wallet>().HasData(
                new Wallet { Id_Wallet = 1, Name = "Loyal-ZD", Rib = "FR 0261 8544 2149 1220 1569", UserId_User = 1  },
                new Wallet { Id_Wallet = 2, Name = "Duck Store", Rib = "FR 0261 8544 2149 1220 1569", UserId_User = 2 },
                new Wallet { Id_Wallet = 3, Name = "Ange", Rib = "FR 0261 8544 2149 1220 1569", Num_Wallet = "3000 3000 3000 3000", Expiration_date = new DateTimeOffset(new DateTime(2024, 5, 20)), Cvc = 123, UserId_User = 3 },
                new Wallet { Id_Wallet = 4, Name = "Baboye", Num_Wallet = "4000 4000 4000 4000", Expiration_date = new DateTimeOffset(new DateTime(2024, 5, 20)), Cvc = 124, UserId_User = 4 }
            );
        }
    }
}
