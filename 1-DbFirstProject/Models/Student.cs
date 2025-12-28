using System;
using System.Collections.Generic;

namespace _1_DbFirstProject.Models
{
    public partial class Student
    {
        public int Id { get; set; }//pk
        public string Name { get; set; } = null!;
        public int Age { get; set; }
    }
}
