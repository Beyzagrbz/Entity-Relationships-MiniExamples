using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2_Entity_CodeFirst.Models
{
    public class Category
    {
        public int Id { get; set; }//PK Kabul eder
        public string Name { get; set; }//Not Null
        public string? Description { get; set; }//Null olabilir
        public ICollection<Product> Products { get; set; } //1-N ilişki
    }
}
