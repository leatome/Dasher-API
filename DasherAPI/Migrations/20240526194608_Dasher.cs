using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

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
                name: "User",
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
                    table.PrimaryKey("PK_User", x => x.Id_User);
                    table.ForeignKey(
                        name: "FK_User_Address_AddressId_Address",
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
                    Quantity = table.Column<int>(type: "integer", nullable: false),
                    UserId_User = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Carts", x => x.Id_Cart);
                    table.ForeignKey(
                        name: "FK_Carts_User_UserId_User",
                        column: x => x.UserId_User,
                        principalTable: "User",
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
                        name: "FK_Followers_User_CompanyId_User",
                        column: x => x.CompanyId_User,
                        principalTable: "User",
                        principalColumn: "Id_User",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Followers_User_UserId_User",
                        column: x => x.UserId_User,
                        principalTable: "User",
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
                        name: "FK_Products_User_CompanyId_User",
                        column: x => x.CompanyId_User,
                        principalTable: "User",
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
                    Number_Of_Registration = table.Column<int>(type: "integer", nullable: false),
                    CompanyId_User = table.Column<int>(type: "integer", nullable: false),
                    CategoryId_Category = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Videos", x => x.Id_Video);
                    table.ForeignKey(
                        name: "FK_Videos_Categories_CategoryId_Category",
                        column: x => x.CategoryId_Category,
                        principalTable: "Categories",
                        principalColumn: "Id_Category");
                    table.ForeignKey(
                        name: "FK_Videos_User_CompanyId_User",
                        column: x => x.CompanyId_User,
                        principalTable: "User",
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
                        name: "FK_Wallets_User_UserId_User",
                        column: x => x.UserId_User,
                        principalTable: "User",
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
                    Amount = table.Column<decimal>(type: "numeric", nullable: false),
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
                        name: "FK_Orders_User_UserId_User",
                        column: x => x.UserId_User,
                        principalTable: "User",
                        principalColumn: "Id_User",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CartsProduct",
                columns: table => new
                {
                    CartsId_Cart = table.Column<int>(type: "integer", nullable: false),
                    ProductsId_Product = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CartsProduct", x => new { x.CartsId_Cart, x.ProductsId_Product });
                    table.ForeignKey(
                        name: "FK_CartsProduct_Carts_CartsId_Cart",
                        column: x => x.CartsId_Cart,
                        principalTable: "Carts",
                        principalColumn: "Id_Cart",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CartsProduct_Products_ProductsId_Product",
                        column: x => x.ProductsId_Product,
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
                        name: "FK_Comments_User_UserId_User",
                        column: x => x.UserId_User,
                        principalTable: "User",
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
                        name: "FK_Likes_User_UserId_User",
                        column: x => x.UserId_User,
                        principalTable: "User",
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
                        name: "FK_Registrations_User_UserId_User",
                        column: x => x.UserId_User,
                        principalTable: "User",
                        principalColumn: "Id_User",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Registrations_Videos_VideoId_Video",
                        column: x => x.VideoId_Video,
                        principalTable: "Videos",
                        principalColumn: "Id_Video",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Carts_UserId_User",
                table: "Carts",
                column: "UserId_User");

            migrationBuilder.CreateIndex(
                name: "IX_CartsProduct_ProductsId_Product",
                table: "CartsProduct",
                column: "ProductsId_Product");

            migrationBuilder.CreateIndex(
                name: "IX_Comments_UserId_User",
                table: "Comments",
                column: "UserId_User");

            migrationBuilder.CreateIndex(
                name: "IX_Comments_VideoId_Video",
                table: "Comments",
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
                name: "IX_User_AddressId_Address",
                table: "User",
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
                name: "CartsProduct");

            migrationBuilder.DropTable(
                name: "Comments");

            migrationBuilder.DropTable(
                name: "Followers");

            migrationBuilder.DropTable(
                name: "Likes");

            migrationBuilder.DropTable(
                name: "Orders");

            migrationBuilder.DropTable(
                name: "Registrations");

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
                name: "User");

            migrationBuilder.DropTable(
                name: "Address");
        }
    }
}
