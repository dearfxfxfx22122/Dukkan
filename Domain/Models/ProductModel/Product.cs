using System;
using System.Collections.Generic;
using System.Text;
using Domain.Models.OrderModel;
using System.ComponentModel.DataAnnotations.Schema;
namespace Domain.Models.ProductModel
{
    public class Product: BaseClass
    {
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string Description { get; set; }
        public int StockQuantity { get; set; }



        
        [ForeignKey("Category")]
        public int CategoryId { get; set; }  //FK
        public Category Category { get; set; }


        // 1 Product can have many OrderItems
        public ICollection<OrderItem> OrderItems { get; set; } = new HashSet<OrderItem>();


    }
}
