

using _3_Entity_Relationship.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace _3_Entity_Relationship.Configs
{
    public class ProductTagConfig : IEntityTypeConfiguration<ProductTag>
    {
        public void Configure(EntityTypeBuilder<ProductTag> builder)
        {
            builder.HasKey(x => new { x.ProductsId, x.TagsId });

            builder.HasOne(x => x.Product)
                   .WithMany(x => x.ProductTags)
                   .HasForeignKey(x => x.ProductsId);

            builder.HasOne(x => x.Tag)
                   .WithMany(x => x.ProductTags)
                   .HasForeignKey(x => x.TagsId);
        }
    }
}
