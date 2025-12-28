using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _3_Entity_Relationship.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }


        public int CategoryId { get; set; } //FK
        public Category Category { get; set; }

        public ProductDetail ProductDetail { get; set; }

        public ICollection<ProductTag> ProductTags { get; set; }
    }
}
