using System;
using System.Collections.Generic;
using System.Text;
using Domain.Models.OrderModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Models.PaymentModel
{
    public class Payment : BaseClass
    {
        public decimal Amount { get; set; }
        public DateTime PaidAt { get; set; }
        public string PaymentMethod { get; set; }

        [ForeignKey("Order")]
        public int OrderId { get; set; } //FK
        public Order Order { get; set; }
    }
}
