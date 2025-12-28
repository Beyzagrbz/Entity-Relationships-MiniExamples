using _4_Mini_ECommerce.Contexts;
using Microsoft.EntityFrameworkCore;

namespace _4_Mini_ECommerce
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using var context = new AppDbContext();

            var products = context.Products
                .Include(p => p.Category)
                .Include(p => p.ProductDetail)
                .Include(p => p.ProductTags)
                    .ThenInclude(pt => pt.Tag)
                .ToList();
            foreach (var p in products)
            {
                Console.WriteLine($"Ürün:{p.Name}");
                Console.WriteLine($"Kategori:{p.Category.Name}");
                Console.WriteLine($"Detay: {p.ProductDetail.Description}");

                Console.WriteLine("Etiketler:");
                foreach (var pt in p.ProductTags)
                {
                    Console.WriteLine($"-{pt.Tag.Name}");

                }
                Console.WriteLine("------");
            }
        }
    }
}
