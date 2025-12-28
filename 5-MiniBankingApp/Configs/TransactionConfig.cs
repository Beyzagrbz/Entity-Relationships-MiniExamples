using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace _5_MiniBankingApp.Configs
{
    public class TransactionConfig : IEntityTypeConfiguration<Transaction>
    {
        public void Configure(EntityTypeBuilder<Transaction> builder)
        {
            builder.HasKey(x => x.Id);

            //TransactionType için fluentApiye ihtiyac yok.

            builder.Property(x => x.TransactionDateTime)
                .IsRequired();

            builder.Property(x => x.TransactionAmount)
                .IsRequired()
                .HasPrecision(18, 2);
        }
    }
}
