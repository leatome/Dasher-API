using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace DasherAPI.Migrations
{
    /// <inheritdoc />
    public partial class init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id_User = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Pseudo = table.Column<string>(type: "text", nullable: false),
                    Password = table.Column<string>(type: "text", nullable: false),
                    Number = table.Column<int>(type: "integer", nullable: false),
                    Email = table.Column<string>(type: "text", nullable: false),
                    Birthday = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Photo = table.Column<string>(type: "text", nullable: false),
                    Role = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id_User);
                });

            migrationBuilder.CreateTable(
                name: "Account_reports",
                columns: table => new
                {
                    Id_Account_report = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Nb_Report = table.Column<int>(type: "integer", nullable: false),
                    Id_User = table.Column<int>(type: "integer", nullable: false),
                    UserId_User = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Account_reports", x => x.Id_Account_report);
                    table.ForeignKey(
                        name: "FK_Account_reports_Users_UserId_User",
                        column: x => x.UserId_User,
                        principalTable: "Users",
                        principalColumn: "Id_User",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Address",
                columns: table => new
                {
                    Id_Address = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Street = table.Column<string>(type: "text", nullable: false),
                    City = table.Column<string>(type: "text", nullable: false),
                    District = table.Column<string>(type: "text", nullable: false),
                    Postal_Code = table.Column<string>(type: "text", nullable: false),
                    Country = table.Column<string>(type: "text", nullable: false),
                    Id_User = table.Column<int>(type: "integer", nullable: false),
                    UserId_User = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Address", x => x.Id_Address);
                    table.ForeignKey(
                        name: "FK_Address_Users_UserId_User",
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
                    Id_User = table.Column<int>(type: "integer", nullable: false),
                    UserId_User = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Followers", x => x.Id_Follower);
                    table.ForeignKey(
                        name: "FK_Followers_Users_UserId_User",
                        column: x => x.UserId_User,
                        principalTable: "Users",
                        principalColumn: "Id_User",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Notifications",
                columns: table => new
                {
                    Id_Notification = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Contents = table.Column<int>(type: "integer", nullable: false),
                    Id_User = table.Column<int>(type: "integer", nullable: false),
                    UserId_User = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Notifications", x => x.Id_Notification);
                    table.ForeignKey(
                        name: "FK_Notifications_Users_UserId_User",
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
                    Publication_Date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Number_Of_Views = table.Column<string>(type: "text", nullable: false),
                    Id_User = table.Column<int>(type: "integer", nullable: false),
                    UserId_User = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Videos", x => x.Id_Video);
                    table.ForeignKey(
                        name: "FK_Videos_Users_UserId_User",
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
                    Rib = table.Column<int>(type: "integer", nullable: false),
                    Id_User = table.Column<int>(type: "integer", nullable: false),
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
                name: "Companies",
                columns: table => new
                {
                    Id_Company = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Description = table.Column<string>(type: "text", nullable: false),
                    Id_Address = table.Column<int>(type: "integer", nullable: false),
                    AddressId_Address = table.Column<int>(type: "integer", nullable: false),
                    Id_User = table.Column<int>(type: "integer", nullable: false),
                    UserId_User = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Companies", x => x.Id_Company);
                    table.ForeignKey(
                        name: "FK_Companies_Address_AddressId_Address",
                        column: x => x.AddressId_Address,
                        principalTable: "Address",
                        principalColumn: "Id_Address",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Companies_Users_UserId_User",
                        column: x => x.UserId_User,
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
                    Publication_Date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Contents = table.Column<string>(type: "text", nullable: false),
                    Id_Video = table.Column<int>(type: "integer", nullable: false),
                    VideoId_Video = table.Column<int>(type: "integer", nullable: false),
                    Id_User = table.Column<int>(type: "integer", nullable: false),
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
                name: "Likes",
                columns: table => new
                {
                    Id_Like = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Id_Video = table.Column<int>(type: "integer", nullable: false),
                    VideoId_Video = table.Column<int>(type: "integer", nullable: false),
                    Id_User = table.Column<int>(type: "integer", nullable: false),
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
                    Id_Video = table.Column<int>(type: "integer", nullable: false),
                    VideoId_Video = table.Column<int>(type: "integer", nullable: false),
                    Id_User = table.Column<int>(type: "integer", nullable: false),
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

            migrationBuilder.CreateTable(
                name: "Video_reports",
                columns: table => new
                {
                    Id_user_report = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Nb_report = table.Column<int>(type: "integer", nullable: false),
                    Id_Video = table.Column<int>(type: "integer", nullable: false),
                    VideoId_Video = table.Column<int>(type: "integer", nullable: false),
                    Id_User = table.Column<int>(type: "integer", nullable: false),
                    UserId_User = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Video_reports", x => x.Id_user_report);
                    table.ForeignKey(
                        name: "FK_Video_reports_Users_UserId_User",
                        column: x => x.UserId_User,
                        principalTable: "Users",
                        principalColumn: "Id_User",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Video_reports_Videos_VideoId_Video",
                        column: x => x.VideoId_Video,
                        principalTable: "Videos",
                        principalColumn: "Id_Video",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Conversations",
                columns: table => new
                {
                    Id_Conversation = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Status_Conversation = table.Column<string>(type: "text", nullable: false),
                    Date_Start = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Id_Company = table.Column<int>(type: "integer", nullable: false),
                    CompanyId_Company = table.Column<int>(type: "integer", nullable: false),
                    Id_User = table.Column<int>(type: "integer", nullable: false),
                    UserId_User = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Conversations", x => x.Id_Conversation);
                    table.ForeignKey(
                        name: "FK_Conversations_Companies_CompanyId_Company",
                        column: x => x.CompanyId_Company,
                        principalTable: "Companies",
                        principalColumn: "Id_Company",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Conversations_Users_UserId_User",
                        column: x => x.UserId_User,
                        principalTable: "Users",
                        principalColumn: "Id_User",
                        onDelete: ReferentialAction.Cascade);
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
                    Date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Id_User = table.Column<int>(type: "integer", nullable: false),
                    UserId_User = table.Column<int>(type: "integer", nullable: false),
                    Id_Company = table.Column<int>(type: "integer", nullable: false),
                    CompanyId_Company = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Gifts", x => x.Id_Gift);
                    table.ForeignKey(
                        name: "FK_Gifts_Companies_CompanyId_Company",
                        column: x => x.CompanyId_Company,
                        principalTable: "Companies",
                        principalColumn: "Id_Company",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Gifts_Users_UserId_User",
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
                    Date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Amount = table.Column<decimal>(type: "numeric", nullable: false),
                    Status_order = table.Column<string>(type: "text", nullable: false),
                    Payment_Method = table.Column<string>(type: "text", nullable: false),
                    Delivery_Address = table.Column<string>(type: "text", nullable: false),
                    Id_User = table.Column<int>(type: "integer", nullable: false),
                    UserId_User = table.Column<int>(type: "integer", nullable: false),
                    Id_Company = table.Column<int>(type: "integer", nullable: false),
                    CompanyId_Company = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.Id_Order);
                    table.ForeignKey(
                        name: "FK_Orders_Companies_CompanyId_Company",
                        column: x => x.CompanyId_Company,
                        principalTable: "Companies",
                        principalColumn: "Id_Company",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Orders_Users_UserId_User",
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
                    Id_Company = table.Column<int>(type: "integer", nullable: false),
                    CompanyId_Company = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.Id_Product);
                    table.ForeignKey(
                        name: "FK_Products_Companies_CompanyId_Company",
                        column: x => x.CompanyId_Company,
                        principalTable: "Companies",
                        principalColumn: "Id_Company",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Lives",
                columns: table => new
                {
                    Id_Live = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Title = table.Column<string>(type: "text", nullable: false),
                    Description = table.Column<string>(type: "text", nullable: false),
                    Date_Start = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Date_End = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Number_Of_Views = table.Column<int>(type: "integer", nullable: false),
                    Id_User = table.Column<int>(type: "integer", nullable: false),
                    UserId_User = table.Column<int>(type: "integer", nullable: false),
                    Id_Gift = table.Column<int>(type: "integer", nullable: false),
                    GiftId_Gift = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Lives", x => x.Id_Live);
                    table.ForeignKey(
                        name: "FK_Lives_Gifts_GiftId_Gift",
                        column: x => x.GiftId_Gift,
                        principalTable: "Gifts",
                        principalColumn: "Id_Gift",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Lives_Users_UserId_User",
                        column: x => x.UserId_User,
                        principalTable: "Users",
                        principalColumn: "Id_User",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Carts",
                columns: table => new
                {
                    Id_Cart = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Quantity = table.Column<int>(type: "integer", nullable: false),
                    Id_User = table.Column<int>(type: "integer", nullable: false),
                    UserId_User = table.Column<int>(type: "integer", nullable: false),
                    Id_Product = table.Column<int>(type: "integer", nullable: false),
                    ProductId_Product = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Carts", x => x.Id_Cart);
                    table.ForeignKey(
                        name: "FK_Carts_Products_ProductId_Product",
                        column: x => x.ProductId_Product,
                        principalTable: "Products",
                        principalColumn: "Id_Product",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Carts_Users_UserId_User",
                        column: x => x.UserId_User,
                        principalTable: "Users",
                        principalColumn: "Id_User",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Transactions",
                columns: table => new
                {
                    Id_Transaction = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Rising = table.Column<decimal>(type: "numeric", nullable: false),
                    Date_of_transaction = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Status_Transaction = table.Column<string>(type: "text", nullable: false),
                    Id_User = table.Column<int>(type: "integer", nullable: false),
                    UserId_User = table.Column<int>(type: "integer", nullable: false),
                    Id_Product = table.Column<int>(type: "integer", nullable: false),
                    ProductId_Product = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Transactions", x => x.Id_Transaction);
                    table.ForeignKey(
                        name: "FK_Transactions_Products_ProductId_Product",
                        column: x => x.ProductId_Product,
                        principalTable: "Products",
                        principalColumn: "Id_Product",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Transactions_Users_UserId_User",
                        column: x => x.UserId_User,
                        principalTable: "Users",
                        principalColumn: "Id_User",
                        onDelete: ReferentialAction.Cascade);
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
                    VideoId_Video = table.Column<int>(type: "integer", nullable: false),
                    Id_Live = table.Column<int>(type: "integer", nullable: false),
                    LiveId_Live = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.Id_Category);
                    table.ForeignKey(
                        name: "FK_Categories_Lives_LiveId_Live",
                        column: x => x.LiveId_Live,
                        principalTable: "Lives",
                        principalColumn: "Id_Live",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Categories_Videos_VideoId_Video",
                        column: x => x.VideoId_Video,
                        principalTable: "Videos",
                        principalColumn: "Id_Video",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Account_reports_UserId_User",
                table: "Account_reports",
                column: "UserId_User");

            migrationBuilder.CreateIndex(
                name: "IX_Address_UserId_User",
                table: "Address",
                column: "UserId_User");

            migrationBuilder.CreateIndex(
                name: "IX_Carts_ProductId_Product",
                table: "Carts",
                column: "ProductId_Product");

            migrationBuilder.CreateIndex(
                name: "IX_Carts_UserId_User",
                table: "Carts",
                column: "UserId_User");

            migrationBuilder.CreateIndex(
                name: "IX_Categories_LiveId_Live",
                table: "Categories",
                column: "LiveId_Live");

            migrationBuilder.CreateIndex(
                name: "IX_Categories_VideoId_Video",
                table: "Categories",
                column: "VideoId_Video");

            migrationBuilder.CreateIndex(
                name: "IX_Comments_UserId_User",
                table: "Comments",
                column: "UserId_User");

            migrationBuilder.CreateIndex(
                name: "IX_Comments_VideoId_Video",
                table: "Comments",
                column: "VideoId_Video");

            migrationBuilder.CreateIndex(
                name: "IX_Companies_AddressId_Address",
                table: "Companies",
                column: "AddressId_Address");

            migrationBuilder.CreateIndex(
                name: "IX_Companies_UserId_User",
                table: "Companies",
                column: "UserId_User");

            migrationBuilder.CreateIndex(
                name: "IX_Conversations_CompanyId_Company",
                table: "Conversations",
                column: "CompanyId_Company");

            migrationBuilder.CreateIndex(
                name: "IX_Conversations_UserId_User",
                table: "Conversations",
                column: "UserId_User");

            migrationBuilder.CreateIndex(
                name: "IX_Followers_UserId_User",
                table: "Followers",
                column: "UserId_User");

            migrationBuilder.CreateIndex(
                name: "IX_Gifts_CompanyId_Company",
                table: "Gifts",
                column: "CompanyId_Company");

            migrationBuilder.CreateIndex(
                name: "IX_Gifts_UserId_User",
                table: "Gifts",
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
                name: "IX_Lives_GiftId_Gift",
                table: "Lives",
                column: "GiftId_Gift");

            migrationBuilder.CreateIndex(
                name: "IX_Lives_UserId_User",
                table: "Lives",
                column: "UserId_User");

            migrationBuilder.CreateIndex(
                name: "IX_Notifications_UserId_User",
                table: "Notifications",
                column: "UserId_User");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_CompanyId_Company",
                table: "Orders",
                column: "CompanyId_Company");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_UserId_User",
                table: "Orders",
                column: "UserId_User");

            migrationBuilder.CreateIndex(
                name: "IX_Products_CompanyId_Company",
                table: "Products",
                column: "CompanyId_Company");

            migrationBuilder.CreateIndex(
                name: "IX_Registrations_UserId_User",
                table: "Registrations",
                column: "UserId_User");

            migrationBuilder.CreateIndex(
                name: "IX_Registrations_VideoId_Video",
                table: "Registrations",
                column: "VideoId_Video");

            migrationBuilder.CreateIndex(
                name: "IX_Transactions_ProductId_Product",
                table: "Transactions",
                column: "ProductId_Product");

            migrationBuilder.CreateIndex(
                name: "IX_Transactions_UserId_User",
                table: "Transactions",
                column: "UserId_User");

            migrationBuilder.CreateIndex(
                name: "IX_Video_reports_UserId_User",
                table: "Video_reports",
                column: "UserId_User");

            migrationBuilder.CreateIndex(
                name: "IX_Video_reports_VideoId_Video",
                table: "Video_reports",
                column: "VideoId_Video");

            migrationBuilder.CreateIndex(
                name: "IX_Videos_UserId_User",
                table: "Videos",
                column: "UserId_User");

            migrationBuilder.CreateIndex(
                name: "IX_Wallets_UserId_User",
                table: "Wallets",
                column: "UserId_User");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Account_reports");

            migrationBuilder.DropTable(
                name: "Carts");

            migrationBuilder.DropTable(
                name: "Categories");

            migrationBuilder.DropTable(
                name: "Comments");

            migrationBuilder.DropTable(
                name: "Conversations");

            migrationBuilder.DropTable(
                name: "Followers");

            migrationBuilder.DropTable(
                name: "Likes");

            migrationBuilder.DropTable(
                name: "Notifications");

            migrationBuilder.DropTable(
                name: "Orders");

            migrationBuilder.DropTable(
                name: "Registrations");

            migrationBuilder.DropTable(
                name: "Transactions");

            migrationBuilder.DropTable(
                name: "Video_reports");

            migrationBuilder.DropTable(
                name: "Wallets");

            migrationBuilder.DropTable(
                name: "Lives");

            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "Videos");

            migrationBuilder.DropTable(
                name: "Gifts");

            migrationBuilder.DropTable(
                name: "Companies");

            migrationBuilder.DropTable(
                name: "Address");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
