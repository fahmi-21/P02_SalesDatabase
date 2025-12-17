using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace P02_SalesDatabase.Models
{
    public class Store
    {
        public int StoreId { get; set; }

        [MaxLength (80)]
        [Unicode (true)]
        public string Name { get; set; } = string.Empty;
        public ICollection<Sale> Sales { get; set; } = new HashSet<Sale>();
    }
}
