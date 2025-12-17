using System;
using P02_SalesDatabase.Data;
using P02_SalesDatabase.Models;
using Microsoft.EntityFrameworkCore;
using P02_SalesDatabase.Models;
using System;
using System.Linq;

namespace P02_SalesDatabase
{
    internal class Program
    {
        static void Main(string[] args)
        {
                 
            using var dbContext = new ApplicationDbContext();
            ApplicationDbContext.SeedData(dbContext);
            Console.WriteLine("Data Has Been Added!");
        }
    }
}
