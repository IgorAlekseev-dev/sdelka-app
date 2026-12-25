using Microsoft.EntityFrameworkCore;
using Sdelka.Domain.Entities;

namespace Sdelka.Infrastructure;

public class SdelkaDbContext : DbContext
{
    private string connectionString;

    public SdelkaDbContext(string connectionString)
    {
        this.connectionString = connectionString;
        AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
    }

    public DbSet<User> Users { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<Deal> Deals { get; set; }
    public DbSet<Transaction> Transactions { get; set; }
    public DbSet<DealHistory> DealHistories { get; set; }
    public DbSet<Notification> Notifications { get; set; }
    public DbSet<Subscription> Subscriptions { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseNpgsql(this.connectionString);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>().ToTable("users");
        modelBuilder.Entity<User>().HasKey("Id");
        modelBuilder.Entity<User>().Property("Id").HasColumnName("id");
        modelBuilder.Entity<User>().Property("FullName").HasColumnName("full_name");
        modelBuilder.Entity<User>().Property("Email").HasColumnName("email");
        modelBuilder.Entity<User>().Property("City").HasColumnName("city");
        modelBuilder.Entity<User>().Property("Balance").HasColumnName("balance");
        modelBuilder.Entity<User>().Property("Role").HasColumnName("role").HasConversion<string>();

        modelBuilder.Entity<Category>().ToTable("categories");
        modelBuilder.Entity<Category>().HasKey("Id");
        modelBuilder.Entity<Category>().Property("Id").HasColumnName("id");
        modelBuilder.Entity<Category>().Property("Name").HasColumnName("name");

        modelBuilder.Entity<Product>().ToTable("products");
        modelBuilder.Entity<Product>().HasKey("Id");
        modelBuilder.Entity<Product>().Property("Id").HasColumnName("id");
        modelBuilder.Entity<Product>().Property("SellerId").HasColumnName("seller_id");
        modelBuilder.Entity<Product>().Property("CategoryId").HasColumnName("category_id");
        modelBuilder.Entity<Product>().Property("Title").HasColumnName("title");
        modelBuilder.Entity<Product>().Property("Description").HasColumnName("description");
        modelBuilder.Entity<Product>().Property("Price").HasColumnName("price");
        modelBuilder.Entity<Product>().Property("WeightKg").HasColumnName("weight_kg");
        modelBuilder.Entity<Product>().Property("City").HasColumnName("city");
        modelBuilder.Entity<Product>().Property("Status").HasColumnName("status").HasConversion<string>();
        modelBuilder.Entity<Product>().Property("CreatedAt").HasColumnName("created_at");
        modelBuilder.Entity<Product>().Property("ImagePath").HasColumnName("image_path");

        modelBuilder.Entity<Deal>().ToTable("deals");
        modelBuilder.Entity<Deal>().HasKey("Id");
        modelBuilder.Entity<Deal>().Property("Id").HasColumnName("id");
        modelBuilder.Entity<Deal>().Property("ProductId").HasColumnName("product_id");
        modelBuilder.Entity<Deal>().Property("BuyerId").HasColumnName("buyer_id");
        modelBuilder.Entity<Deal>().Property("TrackNumber").HasColumnName("track_number");
        modelBuilder.Entity<Deal>().Property("ItemPrice").HasColumnName("item_price");
        modelBuilder.Entity<Deal>().Property("DeliveryFee").HasColumnName("delivery_fee");
        modelBuilder.Entity<Deal>().Property("EscrowFee").HasColumnName("escrow_fee");
        modelBuilder.Entity<Deal>().Property("TotalAmount").HasColumnName("total_amount");
        modelBuilder.Entity<Deal>().Property("DeliveryType").HasColumnName("delivery_type").HasConversion<string>();
        modelBuilder.Entity<Deal>().Property("Status").HasColumnName("status").HasConversion<string>();
        modelBuilder.Entity<Deal>().Property("CreatedAt").HasColumnName("created_at");

        modelBuilder.Entity<Transaction>().ToTable("transactions");
        modelBuilder.Entity<Transaction>().HasKey("Id");
        modelBuilder.Entity<Transaction>().Property("Id").HasColumnName("id");
        modelBuilder.Entity<Transaction>().Property("UserId").HasColumnName("user_id");
        modelBuilder.Entity<Transaction>().Property("DealId").HasColumnName("deal_id");
        modelBuilder.Entity<Transaction>().Property("Type").HasColumnName("type").HasConversion<string>();
        modelBuilder.Entity<Transaction>().Property("Amount").HasColumnName("amount");
        modelBuilder.Entity<Transaction>().Property("CreatedAt").HasColumnName("created_at");

        modelBuilder.Entity<DealHistory>().ToTable("dealhistory");
        modelBuilder.Entity<DealHistory>().HasKey("Id");
        modelBuilder.Entity<DealHistory>().Property("Id").HasColumnName("id");
        modelBuilder.Entity<DealHistory>().Property("DealId").HasColumnName("deal_id");
        modelBuilder.Entity<DealHistory>().Property("Status").HasColumnName("status").HasConversion<string>();
        modelBuilder.Entity<DealHistory>().Property("ChangedAt").HasColumnName("changed_at");

        modelBuilder.Entity<Notification>().ToTable("notifications");
        modelBuilder.Entity<Notification>().HasKey("Id");
        modelBuilder.Entity<Notification>().Property("Id").HasColumnName("id");
        modelBuilder.Entity<Notification>().Property("UserId").HasColumnName("user_id");
        modelBuilder.Entity<Notification>().Property("Title").HasColumnName("title");
        modelBuilder.Entity<Notification>().Property("Message").HasColumnName("message");
        modelBuilder.Entity<Notification>().Property("IsRead").HasColumnName("is_read");
        modelBuilder.Entity<Notification>().Property("CreatedAt").HasColumnName("created_at");

        modelBuilder.Entity<Subscription>().ToTable("subscriptions");
        modelBuilder.Entity<Subscription>().HasKey("Id");
        modelBuilder.Entity<Subscription>().Property("Id").HasColumnName("id");
        modelBuilder.Entity<Subscription>().Property("BuyerId").HasColumnName("buyer_id");
        modelBuilder.Entity<Subscription>().Property("SellerId").HasColumnName("seller_id");
    }
}