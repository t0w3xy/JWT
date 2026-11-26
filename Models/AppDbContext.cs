using Microsoft.EntityFrameworkCore;

namespace ShopApi.Models;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Role> Roles => Set<Role>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Cart> Carts => Set<Cart>();
    public DbSet<CartItem> CartItems => Set<CartItem>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<ProductReservation> ProductReservations => Set<ProductReservation>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Role (1) --- (N) User
        modelBuilder.Entity<User>()
            .HasOne(u => u.Role).WithMany(r => r.Users)
            .HasForeignKey(u => u.RoleId).OnDelete(DeleteBehavior.Restrict);

        // Category (1) --- (N) Category (иерархия)
        modelBuilder.Entity<Category>()
            .HasOne(c => c.ParentCategory).WithMany(c => c.Children)
            .HasForeignKey(c => c.ParentCategoryId).OnDelete(DeleteBehavior.Restrict);

        // Category (1) --- (N) Product
        modelBuilder.Entity<Product>()
            .HasOne(p => p.Category).WithMany(c => c.Products)
            .HasForeignKey(p => p.CategoryId).OnDelete(DeleteBehavior.Restrict);

        // Количество на складе — токен оптимистичной конкурентности:
        // два параллельных резерва не смогут «списать» один и тот же остаток.
        modelBuilder.Entity<Product>()
            .Property(p => p.StockQuantity).IsConcurrencyToken();

        modelBuilder.Entity<Product>().Property(p => p.Price).HasPrecision(18, 2);

        // User (1) --- (1) Cart
        modelBuilder.Entity<Cart>()
            .HasOne(c => c.User).WithOne(u => u.Cart)
            .HasForeignKey<Cart>(c => c.UserId).OnDelete(DeleteBehavior.Restrict);

        // Cart (1) --- (N) CartItem
        modelBuilder.Entity<CartItem>()
            .HasOne(i => i.Cart).WithMany(c => c.CartItems)
            .HasForeignKey(i => i.CartId).OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<CartItem>()
            .HasOne(i => i.Product).WithMany()
            .HasForeignKey(i => i.ProductId).OnDelete(DeleteBehavior.Restrict);

        // User (1) --- (N) Order
        modelBuilder.Entity<Order>()
            .HasOne(o => o.User).WithMany(u => u.Orders)
            .HasForeignKey(o => o.UserId).OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Order>().Property(o => o.TotalAmount).HasPrecision(18, 2);

        // Order (1) --- (N) OrderItem
        modelBuilder.Entity<OrderItem>()
            .HasOne(i => i.Order).WithMany(o => o.OrderItems)
            .HasForeignKey(i => i.OrderId).OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<OrderItem>()
            .HasOne(i => i.Product).WithMany()
            .HasForeignKey(i => i.ProductId).OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<OrderItem>().Property(i => i.UnitPrice).HasPrecision(18, 2);
        modelBuilder.Entity<OrderItem>().Property(i => i.TotalPrice).HasPrecision(18, 2);
        modelBuilder.Entity<ProductReservation>().HasKey(r => r.ReservationId);

        // Product (1) --- (N) ProductReservation, User (1) --- (N) ProductReservation
        modelBuilder.Entity<ProductReservation>()
            .HasOne(r => r.Product).WithMany(p => p.Reservations)
            .HasForeignKey(r => r.ProductId).OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ProductReservation>()
            .HasOne(r => r.User).WithMany(u => u.Reservations)
            .HasForeignKey(r => r.UserId).OnDelete(DeleteBehavior.Restrict);
    }
}
