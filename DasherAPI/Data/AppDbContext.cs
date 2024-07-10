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
            string password = "zZ!1234567";

            string salt = BCrypt.Net.BCrypt.GenerateSalt(15);
            password = BCrypt.Net.BCrypt.HashPassword(password, salt);

            base.OnModelCreating(modelBuilder);

            // Peuplement des données
            modelBuilder.Entity<Address>().HasData(
                new Address { Id_Address = 1, Street = "3 rue de la Haie Coq", City = "Aubervilliers", Postal_Code = "93300", Country = "France" },
                new Address { Id_Address = 2, Street = "6 Rue Yvonne le Tac", City = "Paris", Postal_Code = "75003", Country = "France" },
                new Address { Id_Address = 3, Street = "74 bis Av. Maurice Thorez", City = "Ivry-sur-Seine", Postal_Code = "94200", Country = "France" },
                new Address { Id_Address = 4, Street = "x", City = "x", Postal_Code = "75001", Country = "France" },
                new Address { Id_Address = 5, Street = "xx", City = "xx", Postal_Code = "94200", Country = "France" }
            );

            modelBuilder.Entity<Company>().HasData(
                new Company { Id_User = 1, Name = "Loyal-ZD", Password = password, Number = "0900000000", Email = "company1@dasher.com", Birthday = new DateTimeOffset(new DateTime(2024, 5, 20)), Photo = "Images\\company1.png", Role = "Entreprise", AddressId_Address = 1, Description = "Boutique de grossistes", Kbis = "kbis1" },
                new Company { Id_User = 2, Name = "Dior", Password = password, Number = "0611111111", Email = "company2@dasher.com", Birthday = new DateTimeOffset(new DateTime(2024, 5, 20)), Photo = "Images\\company2.png", Role = "Entreprise", AddressId_Address = 2, Description = "Marque de luxe", Kbis = "kbis2" },
                new Company { Id_User = 3, Name = "Hermes", Password = password, Number = "0122222222", Email = "company3@dasher.com", Birthday = new DateTimeOffset(new DateTime(2024, 5, 20)), Photo = "Images\\company3.png", Role = "Entreprise", AddressId_Address = 3, Description = "Marque de luxe", Kbis = "kbis3" },
                new Company { Id_User = 4, Name = "Albarimi", Password = password, Number = "0611111111", Email = "company4@dasher.com", Birthday = new DateTimeOffset(new DateTime(2024, 5, 20)), Photo = "Images\\company4.png", Role = "Entreprise", AddressId_Address = 4, Description = "Boutique de voiture", Kbis = "kbis4" },
                new Company { Id_User = 5, Name = "Truffaut", Password = password, Number = "0122222222", Email = "company5@dasher.com", Birthday = new DateTimeOffset(new DateTime(2024, 5, 20)), Photo = "Images\\company5.png", Role = "Entreprise", AddressId_Address = 5, Description = "spécialiste jardin, animaux & maison ...", Kbis = "kbis5" }
            );

            modelBuilder.Entity<Customer>().HasData(
                new Customer { Id_User = 6, Name = "Baboye", Password = password, Number = "0123456789", Email = "customer1@dasher.com", Birthday = new DateTimeOffset(new DateTime(2024, 5, 20)), Photo = "Images\\customer1.png", Role = "Utilisateur", Pseudo = "Baba" },
                new Customer { Id_User = 7, Name = "Admin", Password = password, Number = "0122222222", Email = "admin@dasher.com", Birthday = new DateTimeOffset(new DateTime(2024, 5, 20)), Photo = "Images\\admin.png", Role = "Admin", Pseudo = "Admin" }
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
                new Category { Id_Category = 14, Name = "Chaussure", Description = "Basket, Talon, chaussons..." },
                new Category { Id_Category = 15, Name = "Sac", Description = "Homme, femme, enfant,..." },
                new Category { Id_Category = 16, Name = "Autre", Description = "Valise..." },
                new Category { Id_Category = 17, Name = "Voiture", Description = "Couleur, taille, forme..." },
                new Category { Id_Category = 18, Name = "Parfum", Description = "Grande marque..." }

            );

            modelBuilder.Entity<Comment>().HasData(
                new Comment { Id_Comment = 1, Publication_Date = new DateTimeOffset(new DateTime(2024, 5, 20)), Contents = "Excellent !!", VideoId_Video = 1, UserId_User = 1},
                new Comment { Id_Comment = 2, Publication_Date = new DateTimeOffset(new DateTime(2024, 5, 20)), Contents = "Je vais commander tout de suite", VideoId_Video = 1, UserId_User = 2 },
                new Comment {Id_Comment = 3, Publication_Date = new DateTimeOffset(new DateTime(2024, 5, 20)), Contents = "Très utile dans la vie quotidienne, je le recommande", VideoId_Video = 2, UserId_User = 2 },
                new Comment { Id_Comment = 4, Publication_Date = new DateTimeOffset(new DateTime(2024, 5, 20)), Contents = "Je suis fan de cette marque", VideoId_Video = 3, UserId_User = 3 },
                new Comment { Id_Comment = 5, Publication_Date = new DateTimeOffset(new DateTime(2024, 5, 20)), Contents = "Bonne idée de cadeau", VideoId_Video = 4, UserId_User = 3 },
                new Comment { Id_Comment = 6, Publication_Date = new DateTimeOffset(new DateTime(2024, 5, 20)), Contents = "Incroyable !!", VideoId_Video = 5, UserId_User = 1 },
                new Comment { Id_Comment = 7, Publication_Date = new DateTimeOffset(new DateTime(2024, 5, 20)), Contents = "J'en veux aussi !'", VideoId_Video = 6, UserId_User = 4 },
                new Comment { Id_Comment = 8, Publication_Date = new DateTimeOffset(new DateTime(2024, 5, 20)), Contents = "Dasher est vraiment la meilleur application !", VideoId_Video = 7, UserId_User = 1 },
                new Comment { Id_Comment = 9, Publication_Date = new DateTimeOffset(new DateTime(2024, 5, 20)), Contents = "Je suis d'accord !", VideoId_Video = 7, UserId_User = 2 }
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

            modelBuilder.Entity<Order>().HasData(
                new Order { Id_Order = 1, Date = new DateTimeOffset(new DateTime(2024, 5, 20)), Total = 75.43m, Status_order = "En cours", Payment_Method = "CB", AddressId_Address = 1, UserId_User = 1, CartsId_Cart = 1 },
                new Order { Id_Order = 2, Date = new DateTimeOffset(new DateTime(2024, 5, 20)), Total = 74.62m, Status_order = "En livraison", Payment_Method = "CB", AddressId_Address = 2, UserId_User = 2, CartsId_Cart = 2 },
                new Order { Id_Order = 3, Date = new DateTimeOffset(new DateTime(2024, 5, 20)), Total = 259.9m, Status_order = "Terminé", Payment_Method = "CB", AddressId_Address = 3 , UserId_User = 3, CartsId_Cart = 3 }
            );

            modelBuilder.Entity<Product>().HasData(
                new Product { Id_Product = 1, Name = "Valise", Description = "De toute taille", Price = 50m, Stock_Available = 250, CompanyId_User = 1 },
                new Product { Id_Product = 2, Name = "Albarimi", Description = "Voiture couleur bleue", Price = 74599m, Stock_Available = 10, CompanyId_User = 4 },
                new Product { Id_Product = 3, Name = "Sac Dior", Description = "Nouvelle collection", Price = 349m, Stock_Available = 20, CompanyId_User = 2 },
                new Product { Id_Product = 4, Name = "Savon pour chien", Description = "Du magasin truffaut", Price = 9.99m, Stock_Available = 50, CompanyId_User = 5 },
                new Product { Id_Product = 5, Name = "Chausson Piranha", Description = "Taille 40-43", Price = 25.99m, Stock_Available = 100, CompanyId_User = 1 },
                new Product { Id_Product = 6, Name = "HK7", Description = "Existe en couleur noir, rose et bleu", Price = 299m, Stock_Available = 30, CompanyId_User = 3 },
                new Product { Id_Product = 7, Name = "Parfum Dior", Description = "Elégant et mature", Price = 249m, Stock_Available = 30, CompanyId_User = 2 },
                new Product { Id_Product = 8, Name = "Enceinte bluetooth", Description = "Serie DC06", Price = 25.99m, Stock_Available = 40, CompanyId_User = 1 },
                new Product { Id_Product = 9, Name = "Lampe animaux", Description = "4 pièces", Price = 10m, Stock_Available = 20, CompanyId_User = 1 },
                new Product { Id_Product = 10, Name = "Lampe koala", Description = "Taille de 13cm", Price = 15.99m, Stock_Available = 15, CompanyId_User = 1 },
                new Product { Id_Product = 11, Name = "Lampe solaire", Description = "Peut s'allumer de deux manières", Price = 25.99m, Stock_Available = 45, CompanyId_User = 1 },
                new Product { Id_Product = 12, Name = "Stylo anti-stress", Description = "4 pièces", Price = 5.99m, Stock_Available = 120, CompanyId_User = 1 },
                new Product { Id_Product = 13, Name = "Ventilateur portable", Description = "Taille 15cm", Price = 16m, Stock_Available = 200, CompanyId_User = 1 },
                new Product { Id_Product = 14, Name = "Ventilateur de cou", Description = "Ressemble a un casque", Price = 22m, Stock_Available = 150, CompanyId_User = 1 },
                new Product { Id_Product = 15, Name = "Mini ventilateur portable", Description = "5x5cm en étant plié", Price = 25.99m, Stock_Available = 10, CompanyId_User = 1 }
            );

            modelBuilder.Entity<Registration>().HasData(
                new Registration { Id_Registration = 1, VideoId_Video = 1, UserId_User = 1 },
                new Registration { Id_Registration = 2, VideoId_Video = 2, UserId_User = 1 },
                new Registration { Id_Registration = 3, VideoId_Video = 3, UserId_User = 2 }
            );

            modelBuilder.Entity<Video>().HasData(
                new Video { Id_Video = 1, Title = "Valise", Description = "Valise de toutes tailles et couleurs. Lien de mon insta en commentaire", Url = "/Video/valise.mp4", Publication_Date = new DateTimeOffset(new DateTime(2024, 5, 20)), Number_Of_Views = 245, Number_Of_Likes = 25, Number_Of_Registration = 11, CompanyId_User = 1, CategoryId_Category = 16, ProductId_Product = 1 },
                new Video { Id_Video = 2, Title = "Albarimi", Description = "Nouvelle collection de voiture Albarimi", Url = "/Video/voitureAlbarimi.mp4", Publication_Date = new DateTimeOffset(new DateTime(2024, 5, 20)), Number_Of_Views = 552, Number_Of_Likes = 46, Number_Of_Registration = 27, CompanyId_User = 4, CategoryId_Category = 17, ProductId_Product = 2 },
                new Video { Id_Video = 3, Title = "Sac Dior authentique", Description = "Avec ce tuto, plus aucun contrefacon Dior ne vous echappera !", Url = "/Video/sacDior.mp4", Publication_Date = new DateTimeOffset(new DateTime(2024, 5, 20)), Number_Of_Views = 1096, Number_Of_Likes = 577, Number_Of_Registration = 656, CompanyId_User = 2, CategoryId_Category = 15, ProductId_Product = 3 },
                new Video { Id_Video = 4, Title = "Chausson Piranha", Description = "Plante piranha de Mario", Url = "/Video/Video1.mp4", Publication_Date = new DateTimeOffset(new DateTime(2024, 5, 20)), Number_Of_Views = 454, Number_Of_Likes = 375, Number_Of_Registration = 40, CompanyId_User = 1, CategoryId_Category = 14, ProductId_Product = 5 },
                new Video { Id_Video = 5, Title = "Savon pour chien", Description = "Savon ayant des effets demelant pour les chiens a poil long", Url = "/Video/Video2.mp4", Publication_Date = new DateTimeOffset(new DateTime(2024, 5, 20)), Number_Of_Views = 472, Number_Of_Likes = 358, Number_Of_Registration = 155, CompanyId_User = 5, CategoryId_Category = 13, ProductId_Product = 4},
                new Video { Id_Video = 6, Title = "Unboxing nouvelle collection Hermes", Description = "Taille allant de 37 à 45", Url = "/Video/valise.mp4", Publication_Date = new DateTimeOffset(new DateTime(2024, 5, 20)), Number_Of_Views = 245, Number_Of_Likes = 25, Number_Of_Registration = 11, CompanyId_User = 3, CategoryId_Category = 14, ProductId_Product = 6 },
                new Video { Id_Video = 7, Title = "Nouvelle parfum Dior", Description = "Parfum a l'extrait de rose", Url = "/Video/valise.mp4", Publication_Date = new DateTimeOffset(new DateTime(2024, 5, 20)), Number_Of_Views = 552, Number_Of_Likes = 46, Number_Of_Registration = 27, CompanyId_User = 2, CategoryId_Category = 18, ProductId_Product = 7 },
                new Video { Id_Video = 8, Title = "Enceinte bluetooth", Description = "Marque Denmen", Url = "/Video/Enceinte.mp4", Publication_Date = new DateTimeOffset(new DateTime(2024, 5, 20)), Number_Of_Views = 1096, Number_Of_Likes = 577, Number_Of_Registration = 656, CompanyId_User = 1, CategoryId_Category = 1, ProductId_Product = 8 },
                new Video { Id_Video = 9, Title = "Lampe pour enfant", Description = "Petite lampe decorative pour enfant", Url = "/Video/Lampe.mp4", Publication_Date = new DateTimeOffset(new DateTime(2024, 5, 20)), Number_Of_Views = 454, Number_Of_Likes = 375, Number_Of_Registration = 40, CompanyId_User = 1, CategoryId_Category = 5, ProductId_Product = 9 },
                new Video { Id_Video = 10, Title = "Lampe koala", Description = "Lampe en silicone avec télécommande", Url = "/Video/LampeKoala.mp4", Publication_Date = new DateTimeOffset(new DateTime(2024, 5, 20)), Number_Of_Views = 472, Number_Of_Likes = 358, Number_Of_Registration = 155, CompanyId_User = 1, CategoryId_Category = 5, ProductId_Product = 10 },
                new Video { Id_Video = 11, Title = "Lampe solaire ", Description = "Deux couleurs disponible !", Url = "/Video/LampeSolaire.mp4", Publication_Date = new DateTimeOffset(new DateTime(2024, 5, 20)), Number_Of_Views = 245, Number_Of_Likes = 25, Number_Of_Registration = 11, CompanyId_User = 1, CategoryId_Category = 4, ProductId_Product = 11 },
                new Video { Id_Video = 12, Title = "Stylo anti-stress", Description = "Un paquet de 4 stylos anti-stress pour un prix de seulement 5 euros !", Url = "/Video/StyloAntistress.mp4", Publication_Date = new DateTimeOffset(new DateTime(2024, 5, 20)), Number_Of_Views = 552, Number_Of_Likes = 46, Number_Of_Registration = 27, CompanyId_User = 1, CategoryId_Category = 10, ProductId_Product = 12 },
                new Video { Id_Video = 13, Title = "Ventilateur portable", Description = "Contient 6 modes de vitesse. Ventilateur ni trop grand, ni trop petit", Url = "/Video/Ventilo6mode.mp4", Publication_Date = new DateTimeOffset(new DateTime(2024, 5, 20)), Number_Of_Views = 1096, Number_Of_Likes = 577, Number_Of_Registration = 656, CompanyId_User = 1, CategoryId_Category = 4, ProductId_Product = 13 },
                new Video { Id_Video = 14, Title = "Ventilateur de cou", Description = "Avec notre ventilateur de cou, plus besoin de tenir un mini ventilateur", Url = "/Video/VentiloCou.mp4", Publication_Date = new DateTimeOffset(new DateTime(2024, 5, 20)), Number_Of_Views = 454, Number_Of_Likes = 375, Number_Of_Registration = 40, CompanyId_User = 1, CategoryId_Category = 4, ProductId_Product = 14 },
                new Video { Id_Video = 15, Title = "Mini ventilateur portable", Description = "Contient 3 modes et facile a transporter", Url = "/Video/VentiloExplication.mp4", Publication_Date = new DateTimeOffset(new DateTime(2024, 5, 20)), Number_Of_Views = 472, Number_Of_Likes = 358, Number_Of_Registration = 155, CompanyId_User = 1, CategoryId_Category = 4, ProductId_Product = 15 }
            );

            modelBuilder.Entity<Wallet>().HasData(
                new Wallet { Id_Wallet = 1, Name = "Loyal-ZD", Rib = "FR 0261 8544 2149 1220 1569", UserId_User = 1  },
                new Wallet { Id_Wallet = 2, Name = "Dior", Rib = "FR 0261 8544 2149 1220 1569", UserId_User = 2 },
                new Wallet { Id_Wallet = 3, Name = "Hermes", Rib = "FR 0261 8544 2149 1220 1569", Num_Wallet = "3000 3000 3000 3000", Expiration_date = new DateTimeOffset(new DateTime(2024, 5, 20)), Cvc = 123, UserId_User = 3 },
                new Wallet { Id_Wallet = 4, Name = "Baboye", Num_Wallet = "4000 4000 4000 4000", Expiration_date = new DateTimeOffset(new DateTime(2024, 5, 20)), Cvc = 124, UserId_User = 4 }
            );
        }
    }
}
