
using Microsoft.EntityFrameworkCore;
using StockFlow.Domain.Entities;
using StockFlow.Application.Interfaces;

public class AppDbContext(DbContextOptions<AppDbContext> options)
    : DbContext(options), IUnitOfWork
{
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<User> Users => Set<User>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<StockMovement> StockMovements => Set<StockMovement>();

    public override Task<int> SaveChangesAsync(
    CancellationToken cancellationToken = default)
    {
        return base.SaveChangesAsync(cancellationToken);
    }

    protected override void OnModelCreating(ModelBuilder mb)
    {
        base.OnModelCreating(mb);

        mb.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

        mb.Entity<Product>(e =>
        {
            e.Property(p => p.Sku)
                .HasMaxLength(20)
                .IsRequired();

            e.HasIndex(p => p.Sku)
                .IsUnique();

            e.Property(p => p.Name)
                .HasMaxLength(100)
                .IsRequired();

            e.Property(p => p.Description)
                .HasMaxLength(500);

            e.Property(p => p.Price)
                .HasPrecision(18, 2);

            e.Property(p => p.Barcode)
                .HasMaxLength(50);

            e.Property(p => p.CreatedAt)
                .HasDefaultValueSql("SYSUTCDATETIME()");

            var seedDate = new DateTime(
                2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

            e.HasData(
                new Product
                {
                    Id = 1,
                    Sku = "PRD-001",
                    Name = "Clavier mécanique",
                    Price = 189.90m,
                    Quantity = 25,
                    CreatedAt = seedDate,
                    Barcode = "BRC-001",
                    CategoryId = 1
                },
                new Product
                {
                    Id = 2,
                    Sku = "PRD-002",
                    Name = "Souris sans fil",
                    Price = 59.00m,
                    Quantity = 3,
                    CreatedAt = seedDate,
                    Barcode = "BRC-002",
                    CategoryId = 2
                },
                new Product
                {
                    Id = 3,
                    Sku = "PRD-003",
                    Name = "Écran 27 pouces",
                    Price = 899.00m,
                    Quantity = 8,
                    CreatedAt = seedDate,
                    Barcode = "BRC-003",
                    CategoryId = 3
                }
            );
        });

        mb.Entity<Category>(e =>
        {
            e.Property(c => c.Name)
                .HasMaxLength(100)
                .IsRequired();
        });

        mb.Entity<StockMovement>(entity =>
        {
            entity.HasKey(m => m.Id);

            entity.Property(m => m.Type)
                .HasConversion<int>();

            entity.Property(m => m.Reason)
                .HasMaxLength(500);

            // Relation Product - StockMovement
            entity.HasOne(m => m.Product)
                .WithMany(p => p.Movements)
                .HasForeignKey(m => m.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            // Relation User - StockMovement
            entity.HasOne(m => m.User)
                .WithMany()
                .HasForeignKey(m => m.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
