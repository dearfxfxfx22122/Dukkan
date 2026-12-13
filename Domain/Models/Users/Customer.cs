using System;
using System.Collections.Generic;
using System.Text;
using Domain.Models.OrderModel;

namespace Domain.Models.Users

{
    public class Customer : BaseClass
    {
        public string  FullName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }

        public string Address { get; set; }


        // 1 Customer can have many Orders
        public ICollection<Order> Orders { get; set; } = new HashSet<Order>();
    }
}
