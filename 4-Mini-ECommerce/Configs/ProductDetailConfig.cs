using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4_Mini_ECommerce.Configs
{
    public class ProductDetailConfig : IEntityTypeConfiguration<ProductDetail>
    {
        public void Configure(EntityTypeBuilder<ProductDetail> builder)
        {
            // Fluent API burada


            builder.HasKey(x => x.ProductId);

            builder.Property(x => x.Description)
                .IsRequired()
                .HasMaxLength(1000);

            builder.Property(x => x.Color)
                .HasMaxLength(50);

            //1-1 İlişki
            builder.HasOne(x => x.Product)
                .WithOne(x => x.ProductDetail)
                .HasForeignKey<ProductDetail>(x => x.ProductId);
            //bir productın bir product detail ile ilişkisi vardır.
            //bu iliski productDetaildaki ProductId üzerinden Fk ile yürür.

        }
    }
}
