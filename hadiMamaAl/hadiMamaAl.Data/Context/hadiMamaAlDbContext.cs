using hadiMamaAl.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace hadiMamaAl.Data.Context
{
    public class hadiMamaAlDbContext : DbContext
    {
        public hadiMamaAlDbContext(DbContextOptions<hadiMamaAlDbContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // OrderProduct mapping
            modelBuilder.Entity<OrderProductEntity>()
                .HasKey(op => new { op.OrderId, op.ProductId });

            modelBuilder.Entity<OrderProductEntity>()
                .HasOne(op => op.Order)
                .WithMany(o => o.OrderProducts)
                .HasForeignKey(op => op.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<OrderProductEntity>()
                .HasOne(op => op.Product)
                .WithMany(p => p.OrderProducts)
                .HasForeignKey(op => op.ProductId)
                .OnDelete(DeleteBehavior.Restrict); // NO ACTION

            // Global query filter
            modelBuilder.Entity<OrderProductEntity>()
                .HasQueryFilter(op => !op.IsDeleted && !op.Order.IsDeleted);

            // Configurations
            modelBuilder.ApplyConfiguration(new DetailConfiguration());
            modelBuilder.ApplyConfiguration(new OrderConfiguration());
            modelBuilder.ApplyConfiguration(new ProductConfiguration());
            modelBuilder.ApplyConfiguration(new ProductDetailConfiguration());
            modelBuilder.ApplyConfiguration(new UserConfiguration());
        }

        public DbSet<UserEntity> Users => Set<UserEntity>();
        public DbSet<ProductEntity> Products => Set<ProductEntity>();
        public DbSet<OrderEntity> Orders => Set<OrderEntity>();
        public DbSet<OrderProductEntity> OrderProducts => Set<OrderProductEntity>();
        public DbSet<ProductDetailEntity> ProductDetail => Set<ProductDetailEntity>();
        public DbSet<DetailEntity> Details => Set<DetailEntity>();
    }
}
