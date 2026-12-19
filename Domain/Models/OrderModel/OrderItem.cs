using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using Domain.Models.ProductModel;
namespace Domain.Models.OrderModel
  
{
    public class OrderItem:BaseClass
    {
     
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }



        [ForeignKey("Order")]
        public int OrderId { get; set; } //FK
        public Order Order { get; set; }


        [ForeignKey("Product")]
        public int ProductId { get; set; } //FK
        public Product Product { get; set; }
    }
}
