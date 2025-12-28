using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4_Mini_ECommerce.Configs
{
    public class ProductTagConfig : IEntityTypeConfiguration<ProductTag>
    {
        public void Configure(EntityTypeBuilder<ProductTag> builder)
        {
            // Fluent API burada

            builder.HasKey(x=>new {x.ProductId, x.TagId });
            //İKİ TARAFLI İLİŞKİ
            builder.HasOne(x=>x.product)
                .WithMany(x=>x.ProductTags)
                .HasForeignKey(x=>x.ProductId);

            builder.HasOne(x=>x.Tag)
                .WithMany(x=>x.ProductTags)
                .HasForeignKey(x=>x.TagId);
        }
    }
}
