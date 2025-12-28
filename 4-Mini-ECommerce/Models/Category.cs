using _4_Mini_ECommerce.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4_Mini_ECommerce.Models
{
   public class Category
    {
        public int Id { get; set; }
        public int Name { get; set; }

        public ICollection<Product> Products { get; set; }
    }

}
public class Product
{
    public int Id { get; set; }
    public int Name { get; set; }
    public decimal Price { get; set; }

    public int CategoryId { get; set; }//Product tablosunda CategoryId Kolonu olacak
    public Category  Category { get; set; }//C#Nesneye erişim.


    //Product kendi Id si üzrinden ProductDetail a erişecek.
    public ProductDetail ProductDetail { get; set; }

    public ICollection<ProductTag> ProductTags { get; set; }
}

public class ProductDetail
{
    public int ProductId { get; set; }//Hem PK hem FK
    public string Description { get; set; }

    public string? Color { get; set; }

    //Id kısmı productId temsil etmekte.
    public Product Product { get; set; }


}
public class Tag
{
    public int Id { get; set; }
    public int Name { get; set; }

    public ICollection<ProductTag> ProductTags { get; set; }
}

public class ProductTag
{
    //Composite Key Parçaları
    public int ProductId { get; set; }
    //Navigational Properties
    public Product product { get; set; }


    //COMPOSITE KEY Parçaları
    public int TagId { get; set; }
    //Navigational Properties
    public Tag Tag { get; set; }
}