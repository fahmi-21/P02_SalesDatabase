using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace P02_SalesDatabase.Models
{
    public class Product
    {
        public int ProductId { get; set; }

        [MaxLength (50)]
        [Unicode (true)]
        public string Name { get; set; } = string.Empty;
        public double Quantity { get; set; }
        public decimal Price { get; set; }
        public ICollection<Sale> Sales { get; set; } = new HashSet<Sale>();
        /*
         For table Products add string column Description, up to 250 symbols. Use migrations. The migration should
         be named: "ProductsAddColumnDescription". Add a default value for the description property: "No
         description".
         */
        [MaxLength (250)]
        public string Description { get; set; } = "No description";

    }
}
