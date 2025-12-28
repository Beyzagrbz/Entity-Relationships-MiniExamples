using _2_Entity_CodeFirst.Models;
using Microsoft.EntityFrameworkCore;


namespace _2_Entity_CodeFirst.Context
{
    public class AppDbContext:DbContext
    {
        //Hangi Tablolar olacak
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            //Code first DB Burada oluşturulur.
            optionsBuilder.UseSqlServer(
    "Data Source=(localdb)\\MSSQLLocalDB;" +
    "Initial Catalog=EntityCodeFirstDB;" +
    "Integrated Security=True;" +
    "TrustServerCertificate=True");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //Product Price ->decimal(18,2)
            modelBuilder.Entity<Product>()
                .Property(p => p.Price)
                .HasPrecision(18, 2);
            modelBuilder.Entity<Product>();
            base.OnModelCreating(modelBuilder);
        }
    }
}
