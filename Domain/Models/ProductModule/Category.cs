using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Domain.Models.ProductModule
{
    public class Category:BaseClasses
    {
        public string Name { get; set; }
        public string?  Describtion { get; set; }

        public ICollection<Product> Products { get; set; } = new HashSet<Product>();

        

        //Icolliction || IEnumarble || List || Hashset متى استخدم في التعريف
    }
}
