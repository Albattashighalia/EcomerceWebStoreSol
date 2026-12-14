using Domain.Models.OrderModule;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Domain.Models.PaymentModule
{
    public class Payment:BaseClasses
    {
        public decimal Amount { get; set; }
        public decimal Method { get; set; }
        public DateTime PaidAt { get; set; }

        public int OrderId { get; set; }
        [ForeignKey("OrderId")]
        public Order Order { get; set; }
    }
}
