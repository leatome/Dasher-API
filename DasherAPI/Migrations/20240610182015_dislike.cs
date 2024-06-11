using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DasherAPI.Migrations
{
    /// <inheritdoc />
<<<<<<< HEAD
    public partial class dislike : Migration
=======
<<<<<<<< HEAD:DasherAPI/Migrations/20240607154406_Dasher.cs
    public partial class add_dislike : Migration
========
    public partial class dislike : Migration
>>>>>>>> 57e41c8d289de08ca98515241850062116fc3358:DasherAPI/Migrations/20240610182015_dislike.cs
>>>>>>> 57e41c8d289de08ca98515241850062116fc3358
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
                    CategoryId_Category = table.Column<int>(type: "integer", nullable: false)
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
                        name: "FK_Videos_Users_CompanyId_User",
                        column: x => x.CompanyId_User,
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
<<<<<<< HEAD
=======
<<<<<<<< HEAD:DasherAPI/Migrations/20240607154406_Dasher.cs
                name: "Dislike",
                columns: table => new
                {
                    Id_Like = table.Column<int>(type: "integer", nullable: false)
========
>>>>>>> 57e41c8d289de08ca98515241850062116fc3358
                name: "Dislikes",
                columns: table => new
                {
                    Id_Dislike = table.Column<int>(type: "integer", nullable: false)
<<<<<<< HEAD
=======
>>>>>>>> 57e41c8d289de08ca98515241850062116fc3358:DasherAPI/Migrations/20240610182015_dislike.cs
>>>>>>> 57e41c8d289de08ca98515241850062116fc3358
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    VideoId_Video = table.Column<int>(type: "integer", nullable: false),
                    UserId_User = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
<<<<<<< HEAD
=======
<<<<<<<< HEAD:DasherAPI/Migrations/20240607154406_Dasher.cs
                    table.PrimaryKey("PK_Dislike", x => x.Id_Like);
                    table.ForeignKey(
                        name: "FK_Dislike_User_UserId_User",
                        column: x => x.UserId_User,
                        principalTable: "User",
                        principalColumn: "Id_User",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Dislike_Videos_VideoId_Video",
========
>>>>>>> 57e41c8d289de08ca98515241850062116fc3358
                    table.PrimaryKey("PK_Dislikes", x => x.Id_Dislike);
                    table.ForeignKey(
                        name: "FK_Dislikes_Users_UserId_User",
                        column: x => x.UserId_User,
                        principalTable: "Users",
                        principalColumn: "Id_User",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Dislikes_Videos_VideoId_Video",
<<<<<<< HEAD
=======
>>>>>>>> 57e41c8d289de08ca98515241850062116fc3358:DasherAPI/Migrations/20240610182015_dislike.cs
>>>>>>> 57e41c8d289de08ca98515241850062116fc3358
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
                    { 3, "Ivry-sur-Seine", "France", "94200", "74 bis Av. Maurice Thorez" }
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
                    { 14, "Basket, Talon, chaussons...", "Chaussure" }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id_User", "AddressId_Address", "Birthday", "Discriminator", "Email", "Name", "Number", "Password", "Photo", "Pseudo", "Role" },
                values: new object[,]
                {
                    { 4, null, new DateTimeOffset(new DateTime(2024, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 2, 0, 0, 0)), "Customer", "user4@example.com", "Baboye", "0123456789", "123456", "user4.png", "Baba", "Utilisateur" },
                    { 5, null, new DateTimeOffset(new DateTime(2024, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 2, 0, 0, 0)), "Customer", "admin@example.com", "Admin", "0122222222", "1234567", "admin.png", "Admin", "Admin" }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id_User", "AddressId_Address", "Birthday", "Description", "Discriminator", "Email", "Kbis", "Name", "Number", "Password", "Photo", "Role" },
                values: new object[,]
                {
                    { 1, 1, new DateTimeOffset(new DateTime(2024, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 2, 0, 0, 0)), "Boutique de grossistes", "Company", "user1@example.com", "kbis3", "Loyal-ZD", "0900000000", "123", "user1.png", "Entreprise" },
                    { 2, 2, new DateTimeOffset(new DateTime(2024, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 2, 0, 0, 0)), "Boutique de canard", "Company", "user2@example.com", "kbis3", "Paris Duck Store", "0611111111", "1234", "user2.png", "Entreprise" },
                    { 3, 3, new DateTimeOffset(new DateTime(2024, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 2, 0, 0, 0)), "Influenceuse de renommé", "Company", "user3@example.com", "kbis3", "Gbezenou Ange Eleonore Rebecca", "0122222222", "12345", "user3.png", "Influenceur" }
                });

            migrationBuilder.InsertData(
                table: "Wallets",
                columns: new[] { "Id_Wallet", "Cvc", "Expiration_date", "Name", "Num_Wallet", "Rib", "UserId_User" },
                values: new object[] { 4, 124, new DateTimeOffset(new DateTime(2024, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 2, 0, 0, 0)), "Baboye", "4000 4000 4000 4000", null, 4 });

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
                columns: new[] { "Id_Product", "CompanyId_User", "Description", "Name", "Price", "Stock_Available" },
                values: new object[,]
                {
                    { 1, 3, "Couleur rouge", "Rouge a lèvre", 5.49m, 20 },
                    { 2, 2, "20cm", "Lampe canard", 25.99m, 10 },
                    { 3, 3, "Iphone, 2m", "Chargeur", 9.99m, 15 }
                });

            migrationBuilder.InsertData(
                table: "Videos",
                columns: new[] { "Id_Video", "CategoryId_Category", "CompanyId_User", "Description", "Number_Of_Likes", "Number_Of_Registration", "Number_Of_Views", "Number_of_Dislikes", "Publication_Date", "Title", "Url" },
                values: new object[,]
                {
                    { 1, 11, 2, "Bon jeu", 25, 11, 245, 0, new DateTimeOffset(new DateTime(2024, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 2, 0, 0, 0)), "DBD", "https://youtube.com/shorts/tLIiP7bBPR4?si=9-105FnFswVZJVG5" },
                    { 2, 12, 1, "Bientot en rupture de stock", 46, 27, 552, 0, new DateTimeOffset(new DateTime(2024, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 2, 0, 0, 0)), "Gauffre", "https://youtube.com/shorts/SAq-EKGDOSA?si=eQpfynYpcTvML9vX" },
                    { 3, 12, 3, "Marque NongShim", 577, 656, 1096, 0, new DateTimeOffset(new DateTime(2024, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 2, 0, 0, 0)), "Nouilles instantanée", "https://youtube.com/shorts/Q3Qei5-UOps?si=eJT-zoA-YKPUSQAY" },
                    { 4, 14, 1, "Plante piranha de Mario", 375, 40, 454, 0, new DateTimeOffset(new DateTime(2024, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 2, 0, 0, 0)), "Chausson Piranha", "/Video/Video1.mp4" },
                    { 5, 13, 2, "Savon ayant des effets demelant pour les chiens a poil long", 358, 155, 472, 0, new DateTimeOffset(new DateTime(2024, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 2, 0, 0, 0)), "Savon pour chien", "/Video/Video2.mp4" },
                    { 6, 10, 3, "Bougie d'anniversaire", 1297, 478, 1567, 0, new DateTimeOffset(new DateTime(2024, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 2, 0, 0, 0)), "Bougie jouet", "/Video/Video3.mp4" }
                });

            migrationBuilder.InsertData(
                table: "Wallets",
                columns: new[] { "Id_Wallet", "Cvc", "Expiration_date", "Name", "Num_Wallet", "Rib", "UserId_User" },
                values: new object[,]
                {
                    { 1, null, null, "Loyal-ZD", null, "FR 0261 8544 2149 1220 1569", 1 },
                    { 2, null, null, "Duck Store", null, "FR 0261 8544 2149 1220 1569", 2 },
                    { 3, 123, new DateTimeOffset(new DateTime(2024, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 2, 0, 0, 0)), "Ange", "3000 3000 3000 3000", "FR 0261 8544 2149 1220 1569", 3 }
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
                table: "Comments",
                columns: new[] { "Id_Comment", "Contents", "Publication_Date", "UserId_User", "VideoId_Video" },
                values: new object[,]
                {
                    { 1, "Excellent !!", new DateTimeOffset(new DateTime(2024, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 2, 0, 0, 0)), 1, 1 },
                    { 2, "Je vais commander tout de suite", new DateTimeOffset(new DateTime(2024, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 2, 0, 0, 0)), 2, 1 },
                    { 3, "Très utile dans la vie quotidienne, je le recommande", new DateTimeOffset(new DateTime(2024, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 2, 0, 0, 0)), 2, 2 }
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
                table: "Orders",
                columns: new[] { "Id_Order", "AddressId_Address", "CartsId_Cart", "Date", "Payment_Method", "Status_order", "Total", "UserId_User" },
                values: new object[,]
                {
                    { 1, 1, 1, new DateTimeOffset(new DateTime(2024, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 2, 0, 0, 0)), "CB", "En cours", 75.43m, 1 },
                    { 2, 2, 2, new DateTimeOffset(new DateTime(2024, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 2, 0, 0, 0)), "CB", "En livraison", 74.62m, 2 },
                    { 3, 3, 3, new DateTimeOffset(new DateTime(2024, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 2, 0, 0, 0)), "CB", "Terminé", 259.9m, 3 }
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
<<<<<<< HEAD
=======
<<<<<<<< HEAD:DasherAPI/Migrations/20240607154406_Dasher.cs
                name: "IX_Dislike_UserId_User",
                table: "Dislike",
                column: "UserId_User");

            migrationBuilder.CreateIndex(
                name: "IX_Dislike_VideoId_Video",
                table: "Dislike",
========
>>>>>>> 57e41c8d289de08ca98515241850062116fc3358
                name: "IX_Dislikes_UserId_User",
                table: "Dislikes",
                column: "UserId_User");

            migrationBuilder.CreateIndex(
                name: "IX_Dislikes_VideoId_Video",
                table: "Dislikes",
<<<<<<< HEAD
=======
>>>>>>>> 57e41c8d289de08ca98515241850062116fc3358:DasherAPI/Migrations/20240610182015_dislike.cs
>>>>>>> 57e41c8d289de08ca98515241850062116fc3358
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
<<<<<<< HEAD
                name: "Dislikes");
=======
<<<<<<<< HEAD:DasherAPI/Migrations/20240607154406_Dasher.cs
                name: "Dislike");
========
                name: "Dislikes");
>>>>>>>> 57e41c8d289de08ca98515241850062116fc3358:DasherAPI/Migrations/20240610182015_dislike.cs
>>>>>>> 57e41c8d289de08ca98515241850062116fc3358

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
                name: "Products");

            migrationBuilder.DropTable(
                name: "Carts");

            migrationBuilder.DropTable(
                name: "Videos");

            migrationBuilder.DropTable(
                name: "Categories");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Address");
        }
    }
}
