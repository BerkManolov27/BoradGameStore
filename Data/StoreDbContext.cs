using BoardGamesStore.Entities;
using Microsoft.EntityFrameworkCore;

namespace BoardGamesStore.Data;

public class StoreDbContext : DbContext
{
    public StoreDbContext(DbContextOptions<StoreDbContext> options) : base(options)
    {
    }

    public DbSet<Game> Games => Set<Game>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Client> Clients => Set<Client>();
    public DbSet<GameCategory> GamesCategories => Set<GameCategory>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Game>(entity =>
        {
            entity.ToTable("Games", table =>
            {
                table.HasCheckConstraint("CK_Games_Price_Positive", "[Price] > 0");
                table.HasCheckConstraint("CK_Games_Quantity_NonNegative", "[Quantity] >= 0");
            });
            entity.HasKey(g => g.Id);
            entity.Property(g => g.Name).IsRequired().HasMaxLength(150);
            entity.Property(g => g.Price).HasPrecision(10, 2);
        });

        modelBuilder.Entity<Category>(entity =>
        {
            entity.ToTable("Categories");
            entity.HasKey(c => c.Id);
            entity.Property(c => c.Name).IsRequired().HasMaxLength(100);
        });

        modelBuilder.Entity<Client>(entity =>
        {
            entity.ToTable("Clients");
            entity.HasKey(c => c.Id);
            entity.Property(c => c.Name).IsRequired().HasMaxLength(120);
            entity.Property(c => c.Email).IsRequired().HasMaxLength(150);
            entity.Property(c => c.Address).IsRequired().HasMaxLength(250);
            entity.HasIndex(c => c.Email).IsUnique();
        });

        modelBuilder.Entity<GameCategory>(entity =>
        {
            entity.ToTable("GamesCategories");
            entity.HasKey(gc => new { gc.GameId, gc.CategoryId });

            entity.HasOne(gc => gc.Game)
                .WithMany(g => g.GamesCategories)
                .HasForeignKey(gc => gc.GameId);

            entity.HasOne(gc => gc.Category)
                .WithMany(c => c.GamesCategories)
                .HasForeignKey(gc => gc.CategoryId);
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.ToTable("Orders");
            entity.HasKey(o => o.Id);

            entity.HasOne(o => o.Client)
                .WithMany(c => c.Orders)
                .HasForeignKey(o => o.ClientId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.Property(o => o.OrderDate).IsRequired();
        });

        modelBuilder.Entity<OrderItem>(entity =>
        {
            entity.ToTable("OrderItems", table =>
            {
                table.HasCheckConstraint("CK_OrderItems_Quantity_Positive", "[Quantity] > 0");
                table.HasCheckConstraint("CK_OrderItems_UnitPrice_NonNegative", "[UnitPrice] >= 0");
            });
            entity.HasKey(oi => new { oi.OrderId, oi.GameId });
            entity.Property(oi => oi.UnitPrice).HasPrecision(10, 2);

            entity.HasOne(oi => oi.Order)
                .WithMany(o => o.OrderItems)
                .HasForeignKey(oi => oi.OrderId);

            entity.HasOne(oi => oi.Game)
                .WithMany(g => g.OrderItems)
                .HasForeignKey(oi => oi.GameId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
