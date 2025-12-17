using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace P02_SalesDatabase.Models
{
    public class Customer
    {
        public int CustomerId { get; set; }

        [MaxLength (100)]
        [Unicode (true)]
        public string Name { get; set; } = string.Empty;

        [MaxLength (80)]
        [Unicode (false)]
        public string Email { get; set; } = string.Empty;

        [Unicode (false)]
        public string CreditCardNumber { get; set; } = string.Empty;
        public ICollection<Sale> Sales { get; set; } = new HashSet<Sale>();

    }
}
