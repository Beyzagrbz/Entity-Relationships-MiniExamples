using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _3_Entity_Relationship.Models
{
    public class ProductTag
    {
        public int ProductsId { get; set; }
        public Product Product { get; set; }

        public int TagsId { get; set; }
        public Tag Tag { get; set; }

    }
}
