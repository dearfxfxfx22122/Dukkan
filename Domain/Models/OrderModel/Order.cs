using System;
using System.Collections.Generic;
using System.Text;
using Domain.Models.Users;
using Domain.Models.PaymentModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Models.OrderModel
{
    public class Order : BaseClass
    {
        public DateTime OrderDate { get; set; }

        public string OrderStatus { get; set; }

        public decimal TotalAmount { get; set; }

        [ForeignKey("CustomerId")]
        public Customer customer { get; set; }
        public int CustomerId { get; set; }

        public Payment Payment { get; set; }

        public ICollection<OrderItem> OrderItems { get; set; } = new HashSet<OrderItem>();



    }
}
