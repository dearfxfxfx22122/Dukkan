using System;
using System.Collections.Generic;
using System.Text;


namespace Domain.Models.ProductModel
{
    public class Category: BaseClass
    {
        public string Name { get; set; }
        public string? Descripation { get; set; }

        // 1 Category can have many Products
        public ICollection<Product> Products { get; set; }= new HashSet<Product>();
    }
}
