using Microsoft.EntityFrameworkCore;
using _3_Entity_Relationship.Models;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace _3_Entity_Relationship.Configs
{
    public class CategoryConfig : IEntityTypeConfiguration<Category>
    {
        public void Configure(EntityTypeBuilder<Category> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Name).IsRequired().HasMaxLength(50);
        }
    }
}
