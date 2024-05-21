using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DasherAPI.Migrations
{
    /// <inheritdoc />
    public partial class init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Account_reports",
                columns: table => new
                {
                    Id_Account_report = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Nb_Report = table.Column<int>(type: "integer", nullable: false),
                    Id_User = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Account_reports", x => x.Id_Account_report);
                });

            migrationBuilder.CreateTable(
                name: "Address",
                columns: table => new
                {
                    Id_Address = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Street = table.Column<string>(type: "text", nullable: false),
                    City = table.Column<string>(type: "text", nullable: false),
                    Postal_Code = table.Column<string>(type: "text", nullable: false),
                    Country = table.Column<string>(type: "text", nullable: false),
                    Id_User = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Address", x => x.Id_Address);
                });

            migrationBuilder.CreateTable(
                name: "Carts",
                columns: table => new
                {
                    Id_Cart = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Quantity = table.Column<int>(type: "integer", nullable: false),
                    Id_User = table.Column<int>(type: "integer", nullable: false),
                    Id_Product = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Carts", x => x.Id_Cart);
                });

            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    Id_Category = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Description = table.Column<string>(type: "text", nullable: false),
                    Id_Video = table.Column<int>(type: "integer", nullable: false),
                    Id_Live = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.Id_Category);
                });

            migrationBuilder.CreateTable(
                name: "Comments",
                columns: table => new
                {
                    Id_Comment = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Publication_Date = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    Contents = table.Column<string>(type: "text", nullable: false),
                    Id_Video = table.Column<int>(type: "integer", nullable: false),
                    Id_User = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Comments", x => x.Id_Comment);
                });

            migrationBuilder.CreateTable(
                name: "Companies",
                columns: table => new
                {
                    Id_Company = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Description = table.Column<string>(type: "text", nullable: false),
                    Id_Address = table.Column<int>(type: "integer", nullable: false),
                    Id_User = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Companies", x => x.Id_Company);
                });

            migrationBuilder.CreateTable(
                name: "Conversations",
                columns: table => new
                {
                    Id_Conversation = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Contents = table.Column<string>(type: "text", nullable: false),
                    Date_Start = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    Id_Company = table.Column<int>(type: "integer", nullable: false),
                    Id_User = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Conversations", x => x.Id_Conversation);
                });

            migrationBuilder.CreateTable(
                name: "Followers",
                columns: table => new
                {
                    Id_Follower = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Id_User = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Followers", x => x.Id_Follower);
                });

            migrationBuilder.CreateTable(
                name: "Gifts",
                columns: table => new
                {
                    Id_Gift = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Price = table.Column<decimal>(type: "numeric", nullable: false),
                    Img = table.Column<string>(type: "text", nullable: false),
                    Type = table.Column<string>(type: "text", nullable: false),
                    Date = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    Id_User = table.Column<int>(type: "integer", nullable: false),
                    Id_Live = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Gifts", x => x.Id_Gift);
                });

            migrationBuilder.CreateTable(
                name: "Likes",
                columns: table => new
                {
                    Id_Like = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Id_Video = table.Column<int>(type: "integer", nullable: false),
                    Id_User = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Likes", x => x.Id_Like);
                });

            migrationBuilder.CreateTable(
                name: "Lives",
                columns: table => new
                {
                    Id_Live = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Title = table.Column<string>(type: "text", nullable: false),
                    Description = table.Column<string>(type: "text", nullable: false),
                    Date_Start = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Date_End = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Number_Of_Views = table.Column<int>(type: "integer", nullable: false),
                    Id_Company = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Lives", x => x.Id_Live);
                });

            migrationBuilder.CreateTable(
                name: "Notifications",
                columns: table => new
                {
                    Id_Notification = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Contents = table.Column<string>(type: "text", nullable: false),
                    Id_User = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Notifications", x => x.Id_Notification);
                });

            migrationBuilder.CreateTable(
                name: "Orders",
                columns: table => new
                {
                    Id_Order = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Date = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    Amount = table.Column<decimal>(type: "numeric", nullable: false),
                    Status_order = table.Column<string>(type: "text", nullable: false),
                    Payment_Method = table.Column<string>(type: "text", nullable: false),
                    Id_Address = table.Column<int>(type: "integer", nullable: false),
                    Id_User = table.Column<int>(type: "integer", nullable: false),
                    Id_Company = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.Id_Order);
                });

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    Id_Product = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Description = table.Column<string>(type: "text", nullable: false),
                    Price = table.Column<decimal>(type: "numeric", nullable: false),
                    Stock_Available = table.Column<int>(type: "integer", nullable: false),
                    Id_Company = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.Id_Product);
                });

            migrationBuilder.CreateTable(
                name: "Registrations",
                columns: table => new
                {
                    Id_Registration = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Id_Video = table.Column<int>(type: "integer", nullable: false),
                    Id_User = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Registrations", x => x.Id_Registration);
                });

            migrationBuilder.CreateTable(
                name: "Transactions",
                columns: table => new
                {
                    Id_Transaction = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Rising = table.Column<decimal>(type: "numeric", nullable: false),
                    Date_of_transaction = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Status_Transaction = table.Column<string>(type: "text", nullable: false),
                    Id_User = table.Column<int>(type: "integer", nullable: false),
                    Id_Product = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Transactions", x => x.Id_Transaction);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id_User = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Pseudo = table.Column<string>(type: "text", nullable: false),
                    Password = table.Column<string>(type: "text", nullable: false),
                    Number = table.Column<string>(type: "text", nullable: false),
                    Email = table.Column<string>(type: "text", nullable: false),
                    Birthday = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    Photo = table.Column<string>(type: "text", nullable: false),
                    Role = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id_User);
                });

            migrationBuilder.CreateTable(
                name: "Video_reports",
                columns: table => new
                {
                    Id_video_report = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Nb_report = table.Column<int>(type: "integer", nullable: false),
                    Id_Video = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Video_reports", x => x.Id_video_report);
                });

            migrationBuilder.CreateTable(
                name: "Videos",
                columns: table => new
                {
                    Id_Video = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Title = table.Column<string>(type: "text", nullable: false),
                    Description = table.Column<string>(type: "text", nullable: false),
                    Url = table.Column<string>(type: "text", nullable: false),
                    Publication_Date = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    Number_Of_Views = table.Column<int>(type: "integer", nullable: false),
                    Number_Of_Likes = table.Column<int>(type: "integer", nullable: false),
                    Number_Of_Registration = table.Column<int>(type: "integer", nullable: false),
                    Id_User = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Videos", x => x.Id_Video);
                });

            migrationBuilder.CreateTable(
                name: "Wallets",
                columns: table => new
                {
                    Id_Wallet = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Rib = table.Column<string>(type: "text", nullable: true),
                    Num_Wallet = table.Column<string>(type: "text", nullable: true),
                    Expiration_date = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    Cvc = table.Column<int>(type: "integer", nullable: true),
                    Id_User = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Wallets", x => x.Id_Wallet);
                });

            migrationBuilder.InsertData(
                table: "Account_reports",
                columns: new[] { "Id_Account_report", "Id_User", "Nb_Report" },
                values: new object[,]
                {
                    { 1, 1, 10 },
                    { 2, 2, 2 }
                });

            migrationBuilder.InsertData(
                table: "Address",
                columns: new[] { "Id_Address", "City", "Country", "Id_User", "Postal_Code", "Street" },
                values: new object[,]
                {
                    { 1, "Aubervilliers", "France", 1, "93300", "3 rue de la Haie Coq" },
                    { 2, "Paris", "France", 2, "75003", "6 Rue Yvonne le Tac" },
                    { 3, "Ivry-sur-Seine", "France", 1, "94200", "74 bis Av. Maurice Thorez" }
                });

            migrationBuilder.InsertData(
                table: "Carts",
                columns: new[] { "Id_Cart", "Id_Product", "Id_User", "Quantity" },
                values: new object[,]
                {
                    { 1, 1, 1, 5 },
                    { 2, 1, 1, 1 },
                    { 3, 2, 2, 10 }
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id_Category", "Description", "Id_Live", "Id_Video", "Name" },
                values: new object[,]
                {
                    { 1, "T-shirt, pull, short, jean...", 0, 0, "Vêtement homme" },
                    { 2, "T-shirt, pull, short, jean, robe...", 0, 0, "Vêtement femme" },
                    { 3, "Altère, corde à sauter, ballon...", 0, 0, "Sport" },
                    { 4, "Aspirateur, câble/chargeur, souris, manette...", 0, 0, "Technologie" },
                    { 5, "Vase, led, fleur, cadre...", 0, 0, "Maison" },
                    { 6, "Far à paupière, rouge a lèvre, mascarat...", 0, 0, "Maquillage" },
                    { 7, "Mèche, extensions, lisse, bouclées...", 0, 0, "Perruque" },
                    { 8, "Lunette, élastique, barrettes, casquette, bijoux...", 0, 0, "Accessoires" },
                    { 9, "Anime, européens, asiatique, américain...", 0, 0, "Cosplay" },
                    { 10, "Bébé, enfant, chien, chat...", 0, 0, "Jouet" }
                });

            migrationBuilder.InsertData(
                table: "Comments",
                columns: new[] { "Id_Comment", "Contents", "Id_User", "Id_Video", "Publication_Date" },
                values: new object[,]
                {
                    { 1, "Excellent !!", 1, 1, new DateTimeOffset(new DateTime(2024, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { 2, "Je vais commander tout de suite", 2, 1, new DateTimeOffset(new DateTime(2024, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { 3, "Très utile dans la vie quotidienne, je le recommande", 2, 2, new DateTimeOffset(new DateTime(2024, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) }
                });

            migrationBuilder.InsertData(
                table: "Companies",
                columns: new[] { "Id_Company", "Description", "Id_Address", "Id_User", "Name" },
                values: new object[,]
                {
                    { 1, "Boutique de grossistes", 1, 1, "Loyal-ZD" },
                    { 2, "Boutique de canard", 2, 2, "Paris Duck Store" },
                    { 3, "Influenceuse de renommé", 3, 3, "Gbezenou Ange Eleonore Rebecca" }
                });

            migrationBuilder.InsertData(
                table: "Conversations",
                columns: new[] { "Id_Conversation", "Contents", "Date_Start", "Id_Company", "Id_User" },
                values: new object[,]
                {
                    { 1, "Bonjour, je suis très intéressé par ce produit. Pouvez-vous me donner les dimensions?", new DateTimeOffset(new DateTime(2024, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 3, 1 },
                    { 2, "Bonjour, vous pouvez voir les dimensions dans les commentaires de la vidéo.", new DateTimeOffset(new DateTime(2024, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 3, 1 },
                    { 3, "Bonjour", new DateTimeOffset(new DateTime(2024, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 0, 2 }
                });

            migrationBuilder.InsertData(
                table: "Followers",
                columns: new[] { "Id_Follower", "Id_User" },
                values: new object[,]
                {
                    { 1, 2 },
                    { 2, 1 },
                    { 3, 2 }
                });

            migrationBuilder.InsertData(
                table: "Gifts",
                columns: new[] { "Id_Gift", "Date", "Id_Live", "Id_User", "Img", "Name", "Price", "Type" },
                values: new object[,]
                {
                    { 1, new DateTimeOffset(new DateTime(2024, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1, 1, "sucette.png", "Sucette", 4.99m, "idk" },
                    { 2, new DateTimeOffset(new DateTime(2024, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 2, 2, "coeur.png", "Coeur", 2.99m, "idk" },
                    { 3, new DateTimeOffset(new DateTime(2024, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 2, 3, "etoile.png", "Etoile", 1.99m, "idk" }
                });

            migrationBuilder.InsertData(
                table: "Likes",
                columns: new[] { "Id_Like", "Id_User", "Id_Video" },
                values: new object[,]
                {
                    { 1, 2, 1 },
                    { 2, 3, 2 },
                    { 3, 3, 3 }
                });

            migrationBuilder.InsertData(
                table: "Lives",
                columns: new[] { "Id_Live", "Date_End", "Date_Start", "Description", "Id_Company", "Number_Of_Views", "Title" },
                values: new object[,]
                {
                    { 1, null, null, "Vente de maquillage", 1, 20, "Maquillage" },
                    { 2, null, null, "Vente de produits de maison ", 3, 150, "Maison" }
                });

            migrationBuilder.InsertData(
                table: "Notifications",
                columns: new[] { "Id_Notification", "Contents", "Id_User" },
                values: new object[,]
                {
                    { 1, "Vous avez une nouvelle commande", 3 },
                    { 2, "Ajoutez votre adresse", 2 },
                    { 3, "Squeezie a sorti une nouvelle vidéo", 2 }
                });

            migrationBuilder.InsertData(
                table: "Orders",
                columns: new[] { "Id_Order", "Amount", "Date", "Id_Address", "Id_Company", "Id_User", "Payment_Method", "Status_order" },
                values: new object[,]
                {
                    { 1, 20.94m, new DateTimeOffset(new DateTime(2024, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1, 3, 1, "CB", "En cours" },
                    { 2, 12.48m, new DateTimeOffset(new DateTime(2024, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 2, 3, 2, "CB", "En livraison" },
                    { 3, 50.12m, new DateTimeOffset(new DateTime(2024, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 3, 1, 3, "CB", "Terminé" }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id_Product", "Description", "Id_Company", "Name", "Price", "Stock_Available" },
                values: new object[,]
                {
                    { 1, "Couleur rouge", 3, "Rouge a lèvre", 5.49m, 20 },
                    { 2, "20cm", 2, "Lampe canard", 25.99m, 10 },
                    { 3, "Iphone, 2m", 3, "Chargeur", 9.99m, 15 }
                });

            migrationBuilder.InsertData(
                table: "Registrations",
                columns: new[] { "Id_Registration", "Id_User", "Id_Video" },
                values: new object[,]
                {
                    { 1, 1, 1 },
                    { 2, 1, 2 },
                    { 3, 2, 3 }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id_User", "Birthday", "Email", "Name", "Number", "Password", "Photo", "Pseudo", "Role" },
                values: new object[,]
                {
                    { 1, new DateTimeOffset(new DateTime(2024, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "user1@example.com", "Loyal-ZD", "0900000000", "123", "user1.png", "Loyal", "Entreprise" },
                    { 2, new DateTimeOffset(new DateTime(2024, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "user2@example.com", "Paris Duck Store", "0611111111", "1234", "user2.png", "Duck Store", "Entreprise" },
                    { 3, new DateTimeOffset(new DateTime(2024, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "user3@example.com", "Gbezenou Ange Eleonore Rebecca", "0122222222", "12345", "user3.png", "Ange", "Entreprise" },
                    { 4, new DateTimeOffset(new DateTime(2024, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "user4@example.com", "Baboye", "0123456789", "123456", "user4.png", "Baba", "Utilisateur" },
                    { 5, new DateTimeOffset(new DateTime(2024, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "admin@example.com", "Admin", "0122222222", "1234567", "admin.png", "Admin", "Admin" }
                });

            migrationBuilder.InsertData(
                table: "Video_reports",
                columns: new[] { "Id_video_report", "Id_Video", "Nb_report" },
                values: new object[,]
                {
                    { 1, 1, 2 },
                    { 2, 2, 7 },
                    { 3, 3, 14 }
                });

            migrationBuilder.InsertData(
                table: "Videos",
                columns: new[] { "Id_Video", "Description", "Id_User", "Number_Of_Likes", "Number_Of_Registration", "Number_Of_Views", "Publication_Date", "Title", "Url" },
                values: new object[,]
                {
                    { 1, "Bon produit", 2, 25, 11, 245, new DateTimeOffset(new DateTime(2024, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Aled", "lien de partage" },
                    { 2, "Bientot en rupture de stock", 1, 46, 27, 552, new DateTimeOffset(new DateTime(2024, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "oskour", "lien de partage" },
                    { 3, "je sais pas et j'en peux plus", 3, 577, 656, 1096, new DateTimeOffset(new DateTime(2024, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "jpp", "lien de partage" }
                });

            migrationBuilder.InsertData(
                table: "Wallets",
                columns: new[] { "Id_Wallet", "Cvc", "Expiration_date", "Id_User", "Name", "Num_Wallet", "Rib" },
                values: new object[,]
                {
                    { 1, null, null, 1, "Loyal-ZD", null, "FR 0261 8544 2149 1220 1569" },
                    { 2, null, null, 2, "Duck Store", null, "FR 0261 8544 2149 1220 1569" },
                    { 3, 123, new DateTimeOffset(new DateTime(2024, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 3, "Ange", "3000 3000 3000 3000", "FR 0261 8544 2149 1220 1569" },
                    { 4, 124, new DateTimeOffset(new DateTime(2024, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 4, "Baboye", "4000 4000 4000 4000", null }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Account_reports");

            migrationBuilder.DropTable(
                name: "Address");

            migrationBuilder.DropTable(
                name: "Carts");

            migrationBuilder.DropTable(
                name: "Categories");

            migrationBuilder.DropTable(
                name: "Comments");

            migrationBuilder.DropTable(
                name: "Companies");

            migrationBuilder.DropTable(
                name: "Conversations");

            migrationBuilder.DropTable(
                name: "Followers");

            migrationBuilder.DropTable(
                name: "Gifts");

            migrationBuilder.DropTable(
                name: "Likes");

            migrationBuilder.DropTable(
                name: "Lives");

            migrationBuilder.DropTable(
                name: "Notifications");

            migrationBuilder.DropTable(
                name: "Orders");

            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "Registrations");

            migrationBuilder.DropTable(
                name: "Transactions");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Video_reports");

            migrationBuilder.DropTable(
                name: "Videos");

            migrationBuilder.DropTable(
                name: "Wallets");
        }
    }
}
