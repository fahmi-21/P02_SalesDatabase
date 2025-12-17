using System;
using System.Collections.Generic;
using System.Text;

namespace P02_SalesDatabase.Models
{
    public class Sale
    {
        public int SaleId { get; set; }
        public DateTime Date { get; set; }
        public int ProductId { get; set; }
        public Product Product { get; set; } = null!;
        public int CustomerId { get; set; }
        public Customer Customer { get; set; } = null!;
        public int StoreId { get; set; }
        public Store Store { get; set; } = null!;
        /*
         For table Sales make Date column with default value GETDATE() function, called from the database, not the
         application. Use explicit migration. Do not use DateTime.Now! Name the migration “SalesAddDateDefault”.
         After that, open your table data and see if the default value is applied or not. 
         */

    }
}
