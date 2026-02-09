using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QualiTask.Entities;

namespace QualiTask.DataBase.Configration
{
    public class ProductPriceConfiguration : IEntityTypeConfiguration<ProductPrice>
    {
        public void Configure(EntityTypeBuilder<ProductPrice> builder)
        {
            builder.HasKey(p => p.Id);

           
            builder.Property(p => p.Price).HasPrecision(18, 2);

            
            builder.HasIndex(p => new { p.ProductId, p.SupplierId, p.RegionId, p.IsActive })
                   .HasFilter("[IsActive] = 1")
                   .IsUnique();
        }
    }
}
