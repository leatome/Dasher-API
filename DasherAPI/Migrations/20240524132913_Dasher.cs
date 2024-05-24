using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DasherAPI.Migrations
{
    /// <inheritdoc />
    public partial class Dasher : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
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
                    Id_Video = table.Column<int>(type: "integer", nullable: false)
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
                    Kbis = table.Column<string>(type: "text", nullable: false),
                    Id_Address = table.Column<int>(type: "integer", nullable: false),
                    Id_User = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Companies", x => x.Id_Company);
                });

            migrationBuilder.CreateTable(
                name: "Followers",
                columns: table => new
                {
                    Id_Follower = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Id_Company = table.Column<int>(type: "integer", nullable: false),
                    Id_User = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Followers", x => x.Id_Follower);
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
                    Id_Carts = table.Column<int>(type: "integer", nullable: false)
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
                    Id_Company = table.Column<int>(type: "integer", nullable: false),
                    Id_Video = table.Column<int>(type: "integer", nullable: false)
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
                    Id_Company = table.Column<int>(type: "integer", nullable: false)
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
                columns: new[] { "Id_Category", "Description", "Id_Video", "Name" },
                values: new object[,]
                {
                    { 1, "T-shirt, pull, short, jean...", 0, "Vêtement homme" },
                    { 2, "T-shirt, pull, short, jean, robe...", 0, "Vêtement femme" },
                    { 3, "Altère, corde à sauter, ballon...", 0, "Sport" },
                    { 4, "Aspirateur, câble/chargeur, souris, manette...", 0, "Technologie" },
                    { 5, "Vase, led, fleur, cadre...", 0, "Maison" },
                    { 6, "Far à paupière, rouge a lèvre, mascarat...", 0, "Maquillage" },
                    { 7, "Mèche, extensions, lisse, bouclées...", 0, "Perruque" },
                    { 8, "Lunette, élastique, barrettes, casquette, bijoux...", 0, "Accessoires" },
                    { 9, "Anime, européens, asiatique, américain...", 0, "Cosplay" },
                    { 10, "Bébé, enfant, chien, chat...", 0, "Jouet" }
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
                columns: new[] { "Id_Company", "Description", "Id_Address", "Id_User", "Kbis", "Name" },
                values: new object[,]
                {
                    { 1, "Boutique de grossistes", 1, 1, "kbis1", "Loyal-ZD" },
                    { 2, "Boutique de canard", 2, 2, "kbis2", "Paris Duck Store" },
                    { 3, "Influenceuse de renommé", 3, 3, "kbis3", "Gbezenou Ange Eleonore Rebecca" }
                });

            migrationBuilder.InsertData(
                table: "Followers",
                columns: new[] { "Id_Follower", "Id_Company", "Id_User" },
                values: new object[,]
                {
                    { 1, 0, 2 },
                    { 2, 0, 1 },
                    { 3, 0, 2 }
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
                table: "Orders",
                columns: new[] { "Id_Order", "Amount", "Date", "Id_Address", "Id_Carts", "Id_User", "Payment_Method", "Status_order" },
                values: new object[,]
                {
                    { 1, 20.94m, new DateTimeOffset(new DateTime(2024, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1, 1, 1, "CB", "En cours" },
                    { 2, 12.48m, new DateTimeOffset(new DateTime(2024, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 2, 2, 2, "CB", "En livraison" },
                    { 3, 50.12m, new DateTimeOffset(new DateTime(2024, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 3, 3, 3, "CB", "Terminé" }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id_Product", "Description", "Id_Company", "Id_Video", "Name", "Price", "Stock_Available" },
                values: new object[,]
                {
                    { 1, "Couleur rouge", 3, 0, "Rouge a lèvre", 5.49m, 20 },
                    { 2, "20cm", 2, 0, "Lampe canard", 25.99m, 10 },
                    { 3, "Iphone, 2m", 3, 0, "Chargeur", 9.99m, 15 }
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
                table: "Videos",
                columns: new[] { "Id_Video", "Description", "Id_Company", "Number_Of_Likes", "Number_Of_Registration", "Number_Of_Views", "Publication_Date", "Title", "Url" },
                values: new object[,]
                {
                    { 1, "Bon jeu", 2, 25, 11, 245, new DateTimeOffset(new DateTime(2024, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "DBD", "https://youtube.com/shorts/tLIiP7bBPR4?si=9-105FnFswVZJVG5" },
                    { 2, "Bientot en rupture de stock", 1, 46, 27, 552, new DateTimeOffset(new DateTime(2024, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Gauffre", "https://youtube.com/shorts/SAq-EKGDOSA?si=eQpfynYpcTvML9vX" },
                    { 3, "Marque NongShim", 3, 577, 656, 1096, new DateTimeOffset(new DateTime(2024, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Nouilles instantanée", "https://youtube.com/shorts/Q3Qei5-UOps?si=eJT-zoA-YKPUSQAY" }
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
                name: "Followers");

            migrationBuilder.DropTable(
                name: "Likes");

            migrationBuilder.DropTable(
                name: "Orders");

            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "Registrations");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Videos");

            migrationBuilder.DropTable(
                name: "Wallets");
        }
    }
}
