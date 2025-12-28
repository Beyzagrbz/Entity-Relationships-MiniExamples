using _3_Entity_Relationship.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace _3_Entity_Relationship.Configs
{
    public class ProductDetailConfig : IEntityTypeConfiguration<ProductDetail>
    {
        public void Configure(EntityTypeBuilder<ProductDetail> builder)
        {
            builder.HasKey(x => x.ProductId);

            builder.Property(x => x.Description)
                   .IsRequired()
                   .HasMaxLength(500);

            builder.Property(x => x.Color)
                   .HasMaxLength(50);

            builder.HasOne(x => x.Product)
                   .WithOne(x => x.ProductDetail)
                   .HasForeignKey<ProductDetail>(x => x.ProductId);
        }
    }
}
