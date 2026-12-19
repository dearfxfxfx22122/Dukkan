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
        public decimal TotalAmount { get; set; }

        [ForeignKey("Customer")]
        public int CustomerId { get; set; } //FK

        public Customer Customer { get; set; }




        // 1 Order can have many OrderItems
        public ICollection<OrderItem> OrderItems { get; set; } = new HashSet<OrderItem>();

        // 1 Order can have one Payment
        public Payment Payment { get; set; }

    }
}
