using DasherAPI.Modele;
using Microsoft.EntityFrameworkCore;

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
        public DbSet<Address> Addresss { get; set; }
        public DbSet<Carts> Cartss { get; set; }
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
    }
}
