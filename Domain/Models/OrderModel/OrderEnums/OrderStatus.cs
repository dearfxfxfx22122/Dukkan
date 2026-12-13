using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Models.OrderModel.OrderEnums
{
     public enum OrderStatus
    {
        Pending,
        Paid,
        Shipped,
        Delivered,
        Cancelled
    }
}
