using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _3_Entity_Relationship.Models
{
    public class ProductDetail//1-1 İlişki
    {
        public int ProductId { get; set; }//PK+FK Her ürünün en fazla 1 detayı olabilir
        public string Description { get; set; }
        public string? Color { get; set; }

        public Product Product { get; set; }
    }
}
