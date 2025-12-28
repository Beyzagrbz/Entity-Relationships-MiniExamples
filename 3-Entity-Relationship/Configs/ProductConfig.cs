using _3_Entity_Relationship.Models;
using Microsoft.EntityFrameworkCore;


namespace _3_Entity_Relationship.Configs
{
    public class ProductConfig : IEntityTypeConfiguration<Product>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Product> builder)
        {
           builder.HasKey(x => x.Id);

            builder.Property(x => x.Name)
                    .IsRequired()
                    .HasMaxLength(100);

            builder.Property(x => x.Price)
                .HasPrecision(18, 2);

            // 1-N:Category -Products
            builder.HasOne(x => x.Category)
                     .WithMany(x => x.Products)
                     .HasForeignKey(x => x.CategoryId)
                     .OnDelete(DeleteBehavior.Restrict); // isteğe bağlı

        }
    }
}
