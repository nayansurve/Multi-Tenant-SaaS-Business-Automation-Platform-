using Microsoft.EntityFrameworkCore;
using InventorySalesSystem.Entities;
using InventorySalesSystem.DTOs;
namespace InventorySalesSystem.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {

        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            //Fix decimal precision
            modelBuilder.Entity<Product>()
                .Property(p => p.CostPrice)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Product>()
                .Property(p => p.SellingPrice)
                .HasPrecision(18, 2);

            //Unquie category per shop
            modelBuilder.Entity<Category>()
                .HasIndex(c => new { c.Name, c.ShopId })
                .IsUnique();

            modelBuilder.Entity<Product>()
                .HasOne(p => p.Shop)
                .WithMany()
                .HasForeignKey(p => p.ShopId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Product>()
                .HasOne(p => p.Category)
                .WithMany()
                .HasForeignKey(p =>p.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            //Fix decimal precision
            modelBuilder.Entity<Sale>()
                .Property(s => s.TotalAmount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<SaleItem>()
                .Property(s => s.PriceAtTime)
                .HasPrecision(18, 2);

            modelBuilder.Entity<SaleDetailsDto>().HasNoKey();

            modelBuilder.Entity<SaleDetailsDto>()
                .Property(x => x.PriceAtTime)
                .HasPrecision(18, 2);

            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            modelBuilder.Entity<User>()
                .Property(u => u.Role)
                .IsRequired();

            modelBuilder.Entity<DashboardSummaryDto>().HasNoKey();

            modelBuilder.Entity<DailySalesDto>().HasNoKey();

            modelBuilder.Entity<WeeklySalesDto>().HasNoKey();

            modelBuilder.Entity<MonthlySalesDto>().HasNoKey();

            modelBuilder.Entity<QuarterlySalesDto>().HasNoKey();
            
            modelBuilder.Entity<TopProductDto>().HasNoKey();
            
            modelBuilder.Entity<CategoryPerformanceDto>().HasNoKey();
            
            modelBuilder.Entity<LowStockDto>().HasNoKey();
            
            modelBuilder.Entity<ProfitDto>().HasNoKey();

        }

        public DbSet<Shop> Shops { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Sale> Sales { get; set; }
        public DbSet<SaleItem> SalesItems { get; set; }
        public DbSet<SaleDetailsDto> SalesDetails { get; set; }
        public DbSet<DashboardSummaryDto> DashboardSummary { get; set; }
        public DbSet<DailySalesDto> DailySales { get; set; }
        public DbSet<WeeklySalesDto> WeeklySales { get; set; }
        public DbSet<MonthlySalesDto> MonthlySales { get; set; }
        public DbSet<QuarterlySalesDto> QuarterlySales { get; set; }
        public DbSet<TopProductDto> TopProducts { get; set; }
        public DbSet<CategoryPerformanceDto> CategoryPerformance { get; set; }
        public DbSet<LowStockDto> LowStock { get; set; }
        public DbSet<ProfitDto> Profit { get; set; }
    }
}
