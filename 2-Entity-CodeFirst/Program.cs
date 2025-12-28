using _2_Entity_CodeFirst.Context;
using _2_Entity_CodeFirst.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace _2_Entity_CodeFirst
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using var context = new AppDbContext();

            #region ADD - Insert

            // 0) Önce "Kitaplar" kategorisi yoksa ekleyelim (aksi halde FirstOrDefault null dönebilir)
            var kitaplar = context.Categories.FirstOrDefault(c => c.Name == "Kitaplar");
            if (kitaplar == null)
            {
                kitaplar = new Category { Name = "Kitaplar" };
                context.Categories.Add(kitaplar);
                context.SaveChanges();
            }

            // 1) Var olan kategoriye FK ile ürün ekleme
            var productByFk = new Product
            {
                Name = "Roman",
                Price = 120,
                Stock = 50,
                CategoryId = kitaplar.Id
            };
            context.Products.Add(productByFk);
            context.SaveChanges();

            // 2) Navigation property ile ürün ekleme
            var productByNav = new Product
            {
                Name = "Hikaye",
                Price = 100,
                Stock = 100,
                Category = kitaplar
            };
            context.Products.Add(productByNav);
            context.SaveChanges();

            // 3) Yeni kategori + ürünleri tek seferde
            var newCategory = new Category
            {
                Name = "Defterler",
                Description = "Okul defterleri",
                Products = new List<Product>
                {
                    new Product { Name = "Kareli Defter", Price = 20, Stock = 200 },
                    new Product { Name = "Çizgili Defter", Price = 85, Stock = 250 },
                }
            };
            context.Categories.Add(newCategory);
            context.SaveChanges();

            #endregion

            #region UPDATE - Tracking mantığı

            var product = context.Products.Find(productByFk.Id);
            if (product != null)
            {
                product.Name = "Güncellenmiş ürün";
                product.Price += 10;

                // Tracking varsa Update çağırmasan da olur.
                // context.Products.Update(product);

                int affected = context.SaveChanges();
                Console.WriteLine(affected > 0 ? "Güncellendi" : "Güncellenmedi");
            }

            #endregion

            #region REMOVE

            var productToDelete = context.Products.Find(productByNav.Id);
            if (productToDelete != null)
            {
                context.Products.Remove(productToDelete);
                int affected = context.SaveChanges();
                Console.WriteLine(affected > 0 ? "Silindi" : "Silinmedi");
            }

            #endregion

            #region READ - IQueryable

            var query = context.Products.AsQueryable();

            Console.Write("Min Price: ");
            var minPriceText = Console.ReadLine();
            if (decimal.TryParse(minPriceText, out var minPrice))
                query = query.Where(p => p.Price >= minPrice);

            Console.Write("Category Id: ");
            var catIdText = Console.ReadLine();
            if (int.TryParse(catIdText, out var catId))
                query = query.Where(p => p.CategoryId == catId);

            var list = query.OrderBy(p => p.Name).ToList(); // SQL burada çalışır

            foreach (var item in list)
                Console.WriteLine($"{item.Id} - {item.Name} - {item.Price}");

            #endregion

            #region ENTITY STATE

            var p = new Product { Name = "Kitap 3", Price = 450, CategoryId = kitaplar.Id, Stock = 500 };

            Console.WriteLine(context.Entry(p).State); // Detached: context bu entity’yi izlemiyor
            context.Entry(p).State = EntityState.Added;
            Console.WriteLine(context.Entry(p).State); // Added
            context.SaveChanges(); // INSERT

            #endregion

            #region NATIVE SQL

            Console.WriteLine("\nNative SQL\n");

            var result = context.Products
                .FromSqlRaw("SELECT * FROM Products WHERE Id >= {0}", 1)
                .ToList();

            foreach (var item in result)
                Console.WriteLine($"{item.Name} - State: {context.Entry(item).State}");

            int affectedRows = context.Database.ExecuteSqlRaw(
                "UPDATE Products SET Name = {0} WHERE Id = {1}", "Düz Defter", productByFk.Id);

            Console.WriteLine($"Affected rows: {affectedRows}");

            #endregion
        }

        public static List<Product> GetFilterProducts<TKey>(
            Expression<Func<Product, bool>> filter = null,
            Expression<Func<Product, TKey>> orderBy = null)
        {
            using var dbContext = new AppDbContext();
            IQueryable<Product> query = dbContext.Products;

            if (filter != null)
                query = query.Where(filter);

            if (orderBy != null)
                query = query.OrderBy(orderBy);

            return query.ToList();
        }
    }
}
