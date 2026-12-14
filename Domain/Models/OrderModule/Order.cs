using Domain.Models.OrderModule.OrderEnums;
using Domain.Models.PaymentModule;
using Domain.Models.Users;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Models.OrderModule
{
    public class Order:BaseClasses
    {
        public DateTime OrderDate { get; set; }
        public OrderStatus Status { get; set; }
        public decimal TotalAmount { get; set; }

        public int CustomerId { get; set; } 
        public Customer Customer { get; set; } = null!;

        public ICollection<OrderItem> Items { get; set; }
        = new HashSet<OrderItem>();

        public Payment? Payment { get; set; }
    }
}
