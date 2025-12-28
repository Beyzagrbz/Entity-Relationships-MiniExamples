using _4_Mini_ECommerce.Configs;
using _4_Mini_ECommerce.Models;
using Microsoft.EntityFrameworkCore;


namespace _4_Mini_ECommerce.Contexts
{
    public  class AppDbContext:DbContext
    {
        //Tablolar DbContexte Tanıtıldı. EF nin Beyni DbContexttir.
        public DbSet<Category> Categories{ get; set; }
        public DbSet<Product> Products { get; set; }

        public DbSet<Tag> Tags { get; set; }
        public DbSet<ProductTag> ProductTags { get; set; }
       
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=MiniECommerceDb;Integrated Security=False;Connect Timeout=30;Encrypt=False;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False;Command Timeout=30");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            #region Configurasyonları Elle tek tek yapma
            //modelBuilder.ApplyConfiguration(new ProductConfig());
            //modelBuilder.ApplyConfiguration(new ProductDetailConfig());
            //modelBuilder.ApplyConfiguration(new CategoryConfig());
            //modelBuilder.ApplyConfiguration(new TagConfig());
            //modelBuilder.ApplyConfiguration (new ProductTagConfig());
            #endregion


            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ProjectAssembly).Assembly);
            //projectAssemblyin olduğu projeyi tara
            //Ototmatik Tarama EF ile başarıldı.

        }
    }
}
