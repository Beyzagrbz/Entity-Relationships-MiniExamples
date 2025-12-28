using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _5_MiniBankingApp.Configs
{
    public class AccountConfig : IEntityTypeConfiguration<Account>
    {
        public void Configure(EntityTypeBuilder<Account> builder)
        {
            builder.HasKey(x => x.Id);

            builder.HasMany(x=>x.Transactions)
                .WithOne(x=> x.Account)
                .HasForeignKey(x=>x.AccountId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
