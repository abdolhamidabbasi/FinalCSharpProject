using System;
using System.Collections.Generic;
using System.Text;

namespace FinalCSharpProject.DataLayer.Models
{
    public class Term
    {
        public int Id { get; set; }
        public string Code { get; set; }
        public Course Course { get; set; }
        public decimal Price { get; set; }
    }
}
