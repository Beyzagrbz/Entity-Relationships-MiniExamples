

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Security.Cryptography.X509Certificates;

namespace _5_MiniBankingApp.Configs
{
    public class CartConfig : IEntityTypeConfiguration<Cart>
    {
        public void Configure(EntityTypeBuilder<Cart> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(16);

            builder.Property(x => x.Cvv)
                .IsRequired()
                .HasMaxLength(3);
            //1-1 ilişki
            builder.HasOne(x => x.Account)
                .WithOne(x => x.Cart)
                .HasForeignKey<Cart>(x=>x.Id)
                .OnDelete(DeleteBehavior.Cascade);
               

    }
    }
}
