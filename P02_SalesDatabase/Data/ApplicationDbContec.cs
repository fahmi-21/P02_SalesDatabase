using System;
using System.Collections.Generic;
using P02_SalesDatabase.Models;
using Microsoft.EntityFrameworkCore;


namespace P02_SalesDatabase.Data
{
    public class ApplicationDbContext : DbContext
    {
        public DbSet<Product> Products { get; set; } = null!;
        public DbSet<Customer> Customers { get; set; } = null!;
        public DbSet<Store> Stores { get; set; } = null!;
        public DbSet<Sale> Sales { get; set; } = null!;
    
        protected override void OnConfiguring (DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseSqlServer("Data Source=.\\SQLEXPRESS; initial catalog = SalesDatabase;Integrated Security=True;Connect Timeout=30;Encrypt=False;Trust Server Certificate=True;Application Intent=ReadWrite;Multi Subnet Failover=False;Command Timeout=30");
        }
        public static void SeedData(ApplicationDbContext context)
        {
            if (context.Products.Any() || context.Customers.Any() || context.Stores.Any() || context.Sales.Any())
            {
                return;
            }

            // Create products ============================================================================================================
            context.Products.AddRange(
                new Product { Name = "Laptop", Quantity = 20, Price = 1500.00m },
                new Product { Name = "Smartphone", Quantity = 50, Price = 500.00m }
            );

            // Create customers ===========================================================================================================
            context.Customers.AddRange(
                new Customer { Name = "Ahmed Ali", Email = "ahmed.ali@example.com", CreditCardNumber = "1234567890123456" },
                new Customer { Name = "Sara Mohamed", Email = "sara.mohamed@example.com", CreditCardNumber = "6543210987654321" }
            );

            // Create stores ==============================================================================================================
            context.Stores.AddRange(
                new Store { Name = "TechStore" },
                new Store { Name = "MobileShop" }
            );

            // Save the stores first to ensure StoreIds are generated
            context.SaveChanges();

            // Create sales ============================================================================================================
            var sale1 = new Sale { Date = DateTime.Now, ProductId = 1, CustomerId = 1, StoreId = 1 };
            var sale2 = new Sale { Date = DateTime.Now, ProductId = 2, CustomerId = 2, StoreId = 2 };

            context.Sales.AddRange(sale1, sale2);

            // Now save the sales
            context.SaveChanges();
        }
   
    }
}
