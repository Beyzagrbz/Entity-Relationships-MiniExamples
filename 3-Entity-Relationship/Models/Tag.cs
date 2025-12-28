using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _3_Entity_Relationship.Models
{
    public class Tag
    {
        public int Id { get; set; }
        public string Title { get; set; }

        public ICollection<ProductTag> ProductTags { get; set; }
    }
}
