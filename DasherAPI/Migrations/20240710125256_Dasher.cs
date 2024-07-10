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
                    Country = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Address", x => x.Id_Address);
                });

            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    Id_Category = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Description = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.Id_Category);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id_User = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Password = table.Column<string>(type: "text", nullable: false),
                    Number = table.Column<string>(type: "text", nullable: false),
                    Email = table.Column<string>(type: "text", nullable: false),
                    Birthday = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    Photo = table.Column<string>(type: "text", nullable: false),
                    Role = table.Column<string>(type: "text", nullable: false),
                    AddressId_Address = table.Column<int>(type: "integer", nullable: true),
                    Discriminator = table.Column<string>(type: "character varying(8)", maxLength: 8, nullable: false),
                    Description = table.Column<string>(type: "text", nullable: true),
                    Kbis = table.Column<string>(type: "text", nullable: true),
                    Pseudo = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id_User);
                    table.ForeignKey(
                        name: "FK_Users_Address_AddressId_Address",
                        column: x => x.AddressId_Address,
                        principalTable: "Address",
                        principalColumn: "Id_Address");
                });

            migrationBuilder.CreateTable(
                name: "Carts",
                columns: table => new
                {
                    Id_Cart = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Total = table.Column<decimal>(type: "numeric", nullable: false),
                    UserId_User = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Carts", x => x.Id_Cart);
                    table.ForeignKey(
                        name: "FK_Carts_Users_UserId_User",
                        column: x => x.UserId_User,
                        principalTable: "Users",
                        principalColumn: "Id_User",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Followers",
                columns: table => new
                {
                    Id_Follower = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CompanyId_User = table.Column<int>(type: "integer", nullable: false),
                    UserId_User = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Followers", x => x.Id_Follower);
                    table.ForeignKey(
                        name: "FK_Followers_Users_CompanyId_User",
                        column: x => x.CompanyId_User,
                        principalTable: "Users",
                        principalColumn: "Id_User",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Followers_Users_UserId_User",
                        column: x => x.UserId_User,
                        principalTable: "Users",
                        principalColumn: "Id_User",
                        onDelete: ReferentialAction.Cascade);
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
                    Likes = table.Column<int>(type: "integer", nullable: false),
                    Dislikes = table.Column<int>(type: "integer", nullable: false),
                    Sold = table.Column<int>(type: "integer", nullable: false),
                    CompanyId_User = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.Id_Product);
                    table.ForeignKey(
                        name: "FK_Products_Users_CompanyId_User",
                        column: x => x.CompanyId_User,
                        principalTable: "Users",
                        principalColumn: "Id_User",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Tokens",
                columns: table => new
                {
                    Id_Token = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    token = table.Column<string>(type: "text", nullable: false),
                    Expiration_Date = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    Is_Used = table.Column<bool>(type: "boolean", nullable: false),
                    UserId_User = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tokens", x => x.Id_Token);
                    table.ForeignKey(
                        name: "FK_Tokens_Users_UserId_User",
                        column: x => x.UserId_User,
                        principalTable: "Users",
                        principalColumn: "Id_User",
                        onDelete: ReferentialAction.Cascade);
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
                    UserId_User = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Wallets", x => x.Id_Wallet);
                    table.ForeignKey(
                        name: "FK_Wallets_Users_UserId_User",
                        column: x => x.UserId_User,
                        principalTable: "Users",
                        principalColumn: "Id_User",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Orders",
                columns: table => new
                {
                    Id_Order = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Date = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    Total = table.Column<decimal>(type: "numeric", nullable: false),
                    Status_order = table.Column<string>(type: "text", nullable: false),
                    Payment_Method = table.Column<string>(type: "text", nullable: false),
                    AddressId_Address = table.Column<int>(type: "integer", nullable: false),
                    UserId_User = table.Column<int>(type: "integer", nullable: false),
                    CartsId_Cart = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.Id_Order);
                    table.ForeignKey(
                        name: "FK_Orders_Address_AddressId_Address",
                        column: x => x.AddressId_Address,
                        principalTable: "Address",
                        principalColumn: "Id_Address",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Orders_Carts_CartsId_Cart",
                        column: x => x.CartsId_Cart,
                        principalTable: "Carts",
                        principalColumn: "Id_Cart",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Orders_Users_UserId_User",
                        column: x => x.UserId_User,
                        principalTable: "Users",
                        principalColumn: "Id_User",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CartProducts",
                columns: table => new
                {
                    Id_CartProduct = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Quantity = table.Column<int>(type: "integer", nullable: false),
                    Amount = table.Column<decimal>(type: "numeric", nullable: false),
                    CartsId_Cart = table.Column<int>(type: "integer", nullable: false),
                    ProductId_Product = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CartProducts", x => x.Id_CartProduct);
                    table.ForeignKey(
                        name: "FK_CartProducts_Carts_CartsId_Cart",
                        column: x => x.CartsId_Cart,
                        principalTable: "Carts",
                        principalColumn: "Id_Cart",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CartProducts_Products_ProductId_Product",
                        column: x => x.ProductId_Product,
                        principalTable: "Products",
                        principalColumn: "Id_Product",
                        onDelete: ReferentialAction.Cascade);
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
                    Number_of_Dislikes = table.Column<int>(type: "integer", nullable: false),
                    Number_Of_Registration = table.Column<int>(type: "integer", nullable: false),
                    CompanyId_User = table.Column<int>(type: "integer", nullable: false),
                    CategoryId_Category = table.Column<int>(type: "integer", nullable: false),
                    ProductId_Product = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Videos", x => x.Id_Video);
                    table.ForeignKey(
                        name: "FK_Videos_Categories_CategoryId_Category",
                        column: x => x.CategoryId_Category,
                        principalTable: "Categories",
                        principalColumn: "Id_Category",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Videos_Products_ProductId_Product",
                        column: x => x.ProductId_Product,
                        principalTable: "Products",
                        principalColumn: "Id_Product",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Videos_Users_CompanyId_User",
                        column: x => x.CompanyId_User,
                        principalTable: "Users",
                        principalColumn: "Id_User",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Comments",
                columns: table => new
                {
                    Id_Comment = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Publication_Date = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    Contents = table.Column<string>(type: "text", nullable: false),
                    VideoId_Video = table.Column<int>(type: "integer", nullable: false),
                    UserId_User = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Comments", x => x.Id_Comment);
                    table.ForeignKey(
                        name: "FK_Comments_Users_UserId_User",
                        column: x => x.UserId_User,
                        principalTable: "Users",
                        principalColumn: "Id_User",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Comments_Videos_VideoId_Video",
                        column: x => x.VideoId_Video,
                        principalTable: "Videos",
                        principalColumn: "Id_Video",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Dislikes",
                columns: table => new
                {
                    Id_Dislike = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    VideoId_Video = table.Column<int>(type: "integer", nullable: false),
                    UserId_User = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Dislikes", x => x.Id_Dislike);
                    table.ForeignKey(
                        name: "FK_Dislikes_Users_UserId_User",
                        column: x => x.UserId_User,
                        principalTable: "Users",
                        principalColumn: "Id_User",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Dislikes_Videos_VideoId_Video",
                        column: x => x.VideoId_Video,
                        principalTable: "Videos",
                        principalColumn: "Id_Video",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Likes",
                columns: table => new
                {
                    Id_Like = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    VideoId_Video = table.Column<int>(type: "integer", nullable: false),
                    UserId_User = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Likes", x => x.Id_Like);
                    table.ForeignKey(
                        name: "FK_Likes_Users_UserId_User",
                        column: x => x.UserId_User,
                        principalTable: "Users",
                        principalColumn: "Id_User",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Likes_Videos_VideoId_Video",
                        column: x => x.VideoId_Video,
                        principalTable: "Videos",
                        principalColumn: "Id_Video",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Registrations",
                columns: table => new
                {
                    Id_Registration = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    VideoId_Video = table.Column<int>(type: "integer", nullable: false),
                    UserId_User = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Registrations", x => x.Id_Registration);
                    table.ForeignKey(
                        name: "FK_Registrations_Users_UserId_User",
                        column: x => x.UserId_User,
                        principalTable: "Users",
                        principalColumn: "Id_User",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Registrations_Videos_VideoId_Video",
                        column: x => x.VideoId_Video,
                        principalTable: "Videos",
                        principalColumn: "Id_Video",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Address",
                columns: new[] { "Id_Address", "City", "Country", "Postal_Code", "Street" },
                values: new object[,]
                {
                    { 1, "Aubervilliers", "France", "93300", "3 rue de la Haie Coq" },
                    { 2, "Paris", "France", "75003", "6 Rue Yvonne le Tac" },
                    { 3, "Ivry-sur-Seine", "France", "94200", "74 bis Av. Maurice Thorez" },
                    { 4, "x", "France", "75001", "x" },
                    { 5, "xx", "France", "94200", "xx" }
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id_Category", "Description", "Name" },
                values: new object[,]
                {
                    { 1, "T-shirt, pull, short, jean...", "Vêtement homme" },
                    { 2, "T-shirt, pull, short, jean, robe...", "Vêtement femme" },
                    { 3, "Altère, corde à sauter, ballon...", "Sport" },
                    { 4, "Aspirateur, câble/chargeur, souris, manette...", "Technologie" },
                    { 5, "Vase, led, fleur, cadre...", "Maison" },
                    { 6, "Far à paupière, rouge a lèvre, mascarat...", "Maquillage" },
                    { 7, "Mèche, extensions, lisse, bouclées...", "Perruque" },
                    { 8, "Lunette, élastique, barrettes, casquette, bijoux...", "Accessoires" },
                    { 9, "Anime, européens, asiatique, américain...", "Cosplay" },
                    { 10, "Bébé, enfant, chien, chat...", "Jouet" },
                    { 11, "Jeux vidéo, jeux de société...", "Jeux" },
                    { 12, "Dessert, plat, entrée, conserve...", "Alimentaire" },
                    { 13, "Savon, gel douche, shampooing, savon pour chien/chat...", "Soin" },
                    { 14, "Basket, Talon, chaussons...", "Chaussure" },
                    { 15, "Homme, femme, enfant,...", "Sac" },
                    { 16, "Valise...", "Autre" },
                    { 17, "Couleur, taille, forme...", "Voiture" },
                    { 18, "Grande marque...", "Parfum" }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id_User", "AddressId_Address", "Birthday", "Discriminator", "Email", "Name", "Number", "Password", "Photo", "Pseudo", "Role" },
                values: new object[,]
                {
                    { 6, null, new DateTimeOffset(new DateTime(2024, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 2, 0, 0, 0)), "Customer", "customer1@dasher.com", "Baboye", "0123456789", "$2a$15$ikpueRtw3NyKzX7xE2diteijORIq9/vFYcGcSHaYY8btbUR8scROK", "Images\\customer1.png", "Baba", "Utilisateur" },
                    { 7, null, new DateTimeOffset(new DateTime(2024, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 2, 0, 0, 0)), "Customer", "admin@dasher.com", "Admin", "0122222222", "$2a$15$ikpueRtw3NyKzX7xE2diteijORIq9/vFYcGcSHaYY8btbUR8scROK", "Images\\admin.png", "Admin", "Admin" }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id_User", "AddressId_Address", "Birthday", "Description", "Discriminator", "Email", "Kbis", "Name", "Number", "Password", "Photo", "Role" },
                values: new object[,]
                {
                    { 1, 1, new DateTimeOffset(new DateTime(2024, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 2, 0, 0, 0)), "Boutique de grossistes", "Company", "company1@dasher.com", "kbis1", "Loyal-ZD", "0900000000", "$2a$15$ikpueRtw3NyKzX7xE2diteijORIq9/vFYcGcSHaYY8btbUR8scROK", "Images\\company1.png", "Entreprise" },
                    { 2, 2, new DateTimeOffset(new DateTime(2024, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 2, 0, 0, 0)), "Marque de luxe", "Company", "company2@dasher.com", "kbis2", "Dior", "0611111111", "$2a$15$ikpueRtw3NyKzX7xE2diteijORIq9/vFYcGcSHaYY8btbUR8scROK", "Images\\company2.png", "Entreprise" },
                    { 3, 3, new DateTimeOffset(new DateTime(2024, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 2, 0, 0, 0)), "Marque de luxe", "Company", "company3@dasher.com", "kbis3", "Hermes", "0122222222", "$2a$15$ikpueRtw3NyKzX7xE2diteijORIq9/vFYcGcSHaYY8btbUR8scROK", "Images\\company3.png", "Entreprise" },
                    { 4, 4, new DateTimeOffset(new DateTime(2024, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 2, 0, 0, 0)), "Boutique de voiture", "Company", "company4@dasher.com", "kbis4", "Albarimi", "0611111111", "$2a$15$ikpueRtw3NyKzX7xE2diteijORIq9/vFYcGcSHaYY8btbUR8scROK", "Images\\company4.png", "Entreprise" },
                    { 5, 5, new DateTimeOffset(new DateTime(2024, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 2, 0, 0, 0)), "spécialiste jardin, animaux & maison ...", "Company", "company5@dasher.com", "kbis5", "Truffaut", "0122222222", "$2a$15$ikpueRtw3NyKzX7xE2diteijORIq9/vFYcGcSHaYY8btbUR8scROK", "Images\\company5.png", "Entreprise" }
                });

            migrationBuilder.InsertData(
                table: "Carts",
                columns: new[] { "Id_Cart", "Total", "UserId_User" },
                values: new object[,]
                {
                    { 1, 23.45m, 1 },
                    { 2, 51.98m, 1 },
                    { 3, 69.93m, 2 }
                });

            migrationBuilder.InsertData(
                table: "Followers",
                columns: new[] { "Id_Follower", "CompanyId_User", "UserId_User" },
                values: new object[,]
                {
                    { 1, 1, 2 },
                    { 2, 3, 1 },
                    { 3, 2, 4 }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id_Product", "CompanyId_User", "Description", "Dislikes", "Likes", "Name", "Price", "Sold", "Stock_Available" },
                values: new object[,]
                {
                    { 1, 1, "De toute taille", 0, 0, "Valise", 50m, 0, 250 },
                    { 2, 4, "Voiture couleur bleue", 0, 0, "Albarimi", 74599m, 0, 10 },
                    { 3, 2, "Nouvelle collection", 0, 0, "Sac Dior", 349m, 0, 20 },
                    { 4, 5, "Du magasin truffaut", 0, 0, "Savon pour chien", 9.99m, 0, 50 },
                    { 5, 1, "Taille 40-43", 0, 0, "Chausson Piranha", 25.99m, 0, 100 },
                    { 6, 3, "Existe en couleur noir, rose et bleu", 0, 0, "HK7", 299m, 0, 30 },
                    { 7, 2, "Elégant et mature", 0, 0, "Parfum Dior", 249m, 0, 30 },
                    { 8, 1, "Serie DC06", 0, 0, "Enceinte bluetooth", 25.99m, 0, 40 },
                    { 9, 1, "4 pièces", 0, 0, "Lampe animaux", 10m, 0, 20 },
                    { 10, 1, "Taille de 13cm", 0, 0, "Lampe koala", 15.99m, 0, 15 },
                    { 11, 1, "Peut s'allumer de deux manières", 0, 0, "Lampe solaire", 25.99m, 0, 45 },
                    { 12, 1, "4 pièces", 0, 0, "Stylo anti-stress", 5.99m, 0, 120 },
                    { 13, 1, "Taille 15cm", 0, 0, "Ventilateur portable", 16m, 0, 200 },
                    { 14, 1, "Ressemble a un casque", 0, 0, "Ventilateur de cou", 22m, 0, 150 },
                    { 15, 1, "5x5cm en étant plié", 0, 0, "Mini ventilateur portable", 25.99m, 0, 10 }
                });

            migrationBuilder.InsertData(
                table: "Wallets",
                columns: new[] { "Id_Wallet", "Cvc", "Expiration_date", "Name", "Num_Wallet", "Rib", "UserId_User" },
                values: new object[,]
                {
                    { 1, null, null, "Loyal-ZD", null, "FR 0261 8544 2149 1220 1569", 1 },
                    { 2, null, null, "Dior", null, "FR 0261 8544 2149 1220 1569", 2 },
                    { 3, 123, new DateTimeOffset(new DateTime(2024, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 2, 0, 0, 0)), "Hermes", "3000 3000 3000 3000", "FR 0261 8544 2149 1220 1569", 3 },
                    { 4, 124, new DateTimeOffset(new DateTime(2024, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 2, 0, 0, 0)), "Baboye", "4000 4000 4000 4000", null, 4 }
                });

            migrationBuilder.InsertData(
                table: "CartProducts",
                columns: new[] { "Id_CartProduct", "Amount", "CartsId_Cart", "ProductId_Product", "Quantity" },
                values: new object[,]
                {
                    { 1, 23.45m, 1, 1, 5 },
                    { 2, 51.98m, 1, 2, 2 },
                    { 3, 69.93m, 2, 3, 7 },
                    { 4, 4.69m, 2, 1, 1 },
                    { 5, 259.9m, 3, 2, 10 }
                });

            migrationBuilder.InsertData(
                table: "Orders",
                columns: new[] { "Id_Order", "AddressId_Address", "CartsId_Cart", "Date", "Payment_Method", "Status_order", "Total", "UserId_User" },
                values: new object[,]
                {
                    { 1, 1, 1, new DateTimeOffset(new DateTime(2024, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 2, 0, 0, 0)), "CB", "En cours", 75.43m, 1 },
                    { 2, 2, 2, new DateTimeOffset(new DateTime(2024, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 2, 0, 0, 0)), "CB", "En livraison", 74.62m, 2 },
                    { 3, 3, 3, new DateTimeOffset(new DateTime(2024, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 2, 0, 0, 0)), "CB", "Terminé", 259.9m, 3 }
                });

            migrationBuilder.InsertData(
                table: "Videos",
                columns: new[] { "Id_Video", "CategoryId_Category", "CompanyId_User", "Description", "Number_Of_Likes", "Number_Of_Registration", "Number_Of_Views", "Number_of_Dislikes", "ProductId_Product", "Publication_Date", "Title", "Url" },
                values: new object[,]
                {
                    { 1, 16, 1, "Valise de toutes tailles et couleurs. Lien de mon insta en commentaire", 25, 11, 245, 0, 1, new DateTimeOffset(new DateTime(2024, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 2, 0, 0, 0)), "Valise", "/Video/valise.mp4" },
                    { 2, 17, 4, "Nouvelle collection de voiture Albarimi", 46, 27, 552, 0, 2, new DateTimeOffset(new DateTime(2024, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 2, 0, 0, 0)), "Albarimi", "/Video/voitureAlbarimi.mp4" },
                    { 3, 15, 2, "Avec ce tuto, plus aucun contrefacon Dior ne vous echappera !", 577, 656, 1096, 0, 3, new DateTimeOffset(new DateTime(2024, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 2, 0, 0, 0)), "Sac Dior authentique", "/Video/sacDior.mp4" },
                    { 4, 14, 1, "Plante piranha de Mario", 375, 40, 454, 0, 5, new DateTimeOffset(new DateTime(2024, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 2, 0, 0, 0)), "Chausson Piranha", "/Video/Video1.mp4" },
                    { 5, 13, 5, "Savon ayant des effets demelant pour les chiens a poil long", 358, 155, 472, 0, 4, new DateTimeOffset(new DateTime(2024, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 2, 0, 0, 0)), "Savon pour chien", "/Video/Video2.mp4" },
                    { 6, 14, 3, "Taille allant de 37 à 45", 25, 11, 245, 0, 6, new DateTimeOffset(new DateTime(2024, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 2, 0, 0, 0)), "Unboxing nouvelle collection Hermes", "/Video/valise.mp4" },
                    { 7, 18, 2, "Parfum a l'extrait de rose", 46, 27, 552, 0, 7, new DateTimeOffset(new DateTime(2024, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 2, 0, 0, 0)), "Nouvelle parfum Dior", "/Video/valise.mp4" },
                    { 8, 1, 1, "Marque Denmen", 577, 656, 1096, 0, 8, new DateTimeOffset(new DateTime(2024, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 2, 0, 0, 0)), "Enceinte bluetooth", "/Video/Enceinte.mp4" },
                    { 9, 5, 1, "Petite lampe decorative pour enfant", 375, 40, 454, 0, 9, new DateTimeOffset(new DateTime(2024, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 2, 0, 0, 0)), "Lampe pour enfant", "/Video/Lampe.mp4" },
                    { 10, 5, 1, "Lampe en silicone avec télécommande", 358, 155, 472, 0, 10, new DateTimeOffset(new DateTime(2024, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 2, 0, 0, 0)), "Lampe koala", "/Video/LampeKoala.mp4" },
                    { 11, 4, 1, "Deux couleurs disponible !", 25, 11, 245, 0, 11, new DateTimeOffset(new DateTime(2024, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 2, 0, 0, 0)), "Lampe solaire ", "/Video/LampeSolaire.mp4" },
                    { 12, 10, 1, "Un paquet de 4 stylos anti-stress pour un prix de seulement 5 euros !", 46, 27, 552, 0, 12, new DateTimeOffset(new DateTime(2024, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 2, 0, 0, 0)), "Stylo anti-stress", "/Video/StyloAntistress.mp4" },
                    { 13, 4, 1, "Contient 6 modes de vitesse. Ventilateur ni trop grand, ni trop petit", 577, 656, 1096, 0, 13, new DateTimeOffset(new DateTime(2024, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 2, 0, 0, 0)), "Ventilateur portable", "/Video/Ventilo6mode.mp4" },
                    { 14, 4, 1, "Avec notre ventilateur de cou, plus besoin de tenir un mini ventilateur", 375, 40, 454, 0, 14, new DateTimeOffset(new DateTime(2024, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 2, 0, 0, 0)), "Ventilateur de cou", "/Video/VentiloCou.mp4" },
                    { 15, 4, 1, "Contient 3 modes et facile a transporter", 358, 155, 472, 0, 15, new DateTimeOffset(new DateTime(2024, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 2, 0, 0, 0)), "Mini ventilateur portable", "/Video/VentiloExplication.mp4" }
                });

            migrationBuilder.InsertData(
                table: "Comments",
                columns: new[] { "Id_Comment", "Contents", "Publication_Date", "UserId_User", "VideoId_Video" },
                values: new object[,]
                {
                    { 1, "Excellent !!", new DateTimeOffset(new DateTime(2024, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 2, 0, 0, 0)), 1, 1 },
                    { 2, "Je vais commander tout de suite", new DateTimeOffset(new DateTime(2024, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 2, 0, 0, 0)), 2, 1 },
                    { 3, "Très utile dans la vie quotidienne, je le recommande", new DateTimeOffset(new DateTime(2024, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 2, 0, 0, 0)), 2, 2 },
                    { 4, "Je suis fan de cette marque", new DateTimeOffset(new DateTime(2024, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 2, 0, 0, 0)), 3, 3 },
                    { 5, "Bonne idée de cadeau", new DateTimeOffset(new DateTime(2024, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 2, 0, 0, 0)), 3, 4 },
                    { 6, "Incroyable !!", new DateTimeOffset(new DateTime(2024, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 2, 0, 0, 0)), 1, 5 },
                    { 7, "J'en veux aussi !'", new DateTimeOffset(new DateTime(2024, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 2, 0, 0, 0)), 4, 6 },
                    { 8, "Dasher est vraiment la meilleur application !", new DateTimeOffset(new DateTime(2024, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 2, 0, 0, 0)), 1, 7 },
                    { 9, "Je suis d'accord !", new DateTimeOffset(new DateTime(2024, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 2, 0, 0, 0)), 2, 7 }
                });

            migrationBuilder.InsertData(
                table: "Likes",
                columns: new[] { "Id_Like", "UserId_User", "VideoId_Video" },
                values: new object[,]
                {
                    { 1, 2, 1 },
                    { 2, 3, 2 },
                    { 3, 3, 3 }
                });

            migrationBuilder.InsertData(
                table: "Registrations",
                columns: new[] { "Id_Registration", "UserId_User", "VideoId_Video" },
                values: new object[,]
                {
                    { 1, 1, 1 },
                    { 2, 1, 2 },
                    { 3, 2, 3 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_CartProducts_CartsId_Cart",
                table: "CartProducts",
                column: "CartsId_Cart");

            migrationBuilder.CreateIndex(
                name: "IX_CartProducts_ProductId_Product",
                table: "CartProducts",
                column: "ProductId_Product");

            migrationBuilder.CreateIndex(
                name: "IX_Carts_UserId_User",
                table: "Carts",
                column: "UserId_User");

            migrationBuilder.CreateIndex(
                name: "IX_Comments_UserId_User",
                table: "Comments",
                column: "UserId_User");

            migrationBuilder.CreateIndex(
                name: "IX_Comments_VideoId_Video",
                table: "Comments",
                column: "VideoId_Video");

            migrationBuilder.CreateIndex(
                name: "IX_Dislikes_UserId_User",
                table: "Dislikes",
                column: "UserId_User");

            migrationBuilder.CreateIndex(
                name: "IX_Dislikes_VideoId_Video",
                table: "Dislikes",
                column: "VideoId_Video");

            migrationBuilder.CreateIndex(
                name: "IX_Followers_CompanyId_User",
                table: "Followers",
                column: "CompanyId_User");

            migrationBuilder.CreateIndex(
                name: "IX_Followers_UserId_User",
                table: "Followers",
                column: "UserId_User");

            migrationBuilder.CreateIndex(
                name: "IX_Likes_UserId_User",
                table: "Likes",
                column: "UserId_User");

            migrationBuilder.CreateIndex(
                name: "IX_Likes_VideoId_Video",
                table: "Likes",
                column: "VideoId_Video");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_AddressId_Address",
                table: "Orders",
                column: "AddressId_Address");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_CartsId_Cart",
                table: "Orders",
                column: "CartsId_Cart");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_UserId_User",
                table: "Orders",
                column: "UserId_User");

            migrationBuilder.CreateIndex(
                name: "IX_Products_CompanyId_User",
                table: "Products",
                column: "CompanyId_User");

            migrationBuilder.CreateIndex(
                name: "IX_Registrations_UserId_User",
                table: "Registrations",
                column: "UserId_User");

            migrationBuilder.CreateIndex(
                name: "IX_Registrations_VideoId_Video",
                table: "Registrations",
                column: "VideoId_Video");

            migrationBuilder.CreateIndex(
                name: "IX_Tokens_UserId_User",
                table: "Tokens",
                column: "UserId_User");

            migrationBuilder.CreateIndex(
                name: "IX_Users_AddressId_Address",
                table: "Users",
                column: "AddressId_Address");

            migrationBuilder.CreateIndex(
                name: "IX_Videos_CategoryId_Category",
                table: "Videos",
                column: "CategoryId_Category");

            migrationBuilder.CreateIndex(
                name: "IX_Videos_CompanyId_User",
                table: "Videos",
                column: "CompanyId_User");

            migrationBuilder.CreateIndex(
                name: "IX_Videos_ProductId_Product",
                table: "Videos",
                column: "ProductId_Product");

            migrationBuilder.CreateIndex(
                name: "IX_Wallets_UserId_User",
                table: "Wallets",
                column: "UserId_User");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CartProducts");

            migrationBuilder.DropTable(
                name: "Comments");

            migrationBuilder.DropTable(
                name: "Dislikes");

            migrationBuilder.DropTable(
                name: "Followers");

            migrationBuilder.DropTable(
                name: "Likes");

            migrationBuilder.DropTable(
                name: "Orders");

            migrationBuilder.DropTable(
                name: "Registrations");

            migrationBuilder.DropTable(
                name: "Tokens");

            migrationBuilder.DropTable(
                name: "Wallets");

            migrationBuilder.DropTable(
                name: "Carts");

            migrationBuilder.DropTable(
                name: "Videos");

            migrationBuilder.DropTable(
                name: "Categories");

            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Address");
        }
    }
}
