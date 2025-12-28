using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4_Mini_ECommerce.Configs
{
    public class TagConfig : IEntityTypeConfiguration<Tag>
    {
        public void Configure(EntityTypeBuilder<Tag> builder)
        {
            // Fluent API burada 

            builder.HasKey(x => x.Id);

            builder.Property(x=>x.Name)
                .IsRequired()
                .HasMaxLength(50);
            //İlişki productTagda verildi.
        }
    }
}
