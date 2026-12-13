using System;
using System.Collections.Generic;
using System.Text;
using Domain.Models.OrderModel;

namespace Domain.Models.PaymentModel
{
    public class Payment : BaseClass
    {
        public decimal Amount { get; set; }
        public DateTime PaidAt { get; set; }
        public string PaymentMethod { get; set; }

        public int OrderId { get; set; } //FK
        public Order Order { get; set; }
    }
}
