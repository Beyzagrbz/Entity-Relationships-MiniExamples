using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _3_Entity_Relationship.Models
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; }

        //1 Product - N Category
        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
