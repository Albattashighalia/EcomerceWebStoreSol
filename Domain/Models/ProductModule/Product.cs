using Domain.Models.OrderModule;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Domain.Models.ProductModule
{
    public class Product:BaseClasses
    {
        public string name { get; set; }
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public decimal StockQuantity { get; set; }

        public int CategoryId { get; set; }
        [ForeignKey("CategoryId")]
        public Category Category { get; set; }

        public ICollection<OrderItem> OrderItems { get; set; }
        = new HashSet<OrderItem>();
    }
}
