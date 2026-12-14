using Domain.Models.OrderModule;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Domain.Models.Users
{
    public class Customer:BaseClasses
    {
        [Required(ErrorMessage ="Full Name is Required")]
        public string FullName  { get; set; }

        [Required(ErrorMessage ="Email is Required")]
        public string Email { get; set; }
        [Required(ErrorMessage = "Phone is Required")]
        public string? Phone { get; set; }
        [Required(ErrorMessage = "Address is Required")]
        public string? Address { get; set; }

        public ICollection<Order> Orders { get; set; }
        = new List<Order>();
    }
}
