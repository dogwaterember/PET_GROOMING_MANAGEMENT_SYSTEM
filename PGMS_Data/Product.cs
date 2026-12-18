using System;
using System.Collections.Generic;
using System.Text;

namespace PGMS_Data
{
    public class Product
    {
        public int ProductID { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Stock { get; set; }
    }
}
