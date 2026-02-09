using Microsoft.EntityFrameworkCore;
using QualiTask.Entities;

namespace QualiTask.DataBase
{
    public class AppDbContext:DbContext
    {
        public DbSet<Product> Products { get; set; }
        public DbSet<Supplier> Suppliers { get; set; }
        public DbSet<Region> Regions { get; set; }
        public DbSet<ProductPrice> ProductPrices { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<CartItem> CartItems { get; set; }
        public AppDbContext(DbContextOptions<AppDbContext> option) : base(option) { }
        //عشان اخلي حجم السترينج ثابت عند الكل 
        protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
        {
           
            configurationBuilder.Properties<string>().HaveMaxLength(60);
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            //يظبط ال decimal for productPrice
            modelBuilder.Entity<ProductPrice>()
            .Property(p => p.Price)
            .HasPrecision(18, 2);
            //يظبط ال decimal for cartitem
            modelBuilder.Entity<CartItem>()
                .Property(p => p.FinalPrice)
                .HasPrecision(18, 2);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

        }
    }
}
