using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using SultanHome.Entity;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SultanHome.DataAccess
{
    internal class SultanHomeContext : DbContext
    {
        public SultanHomeContext() { }

        public SultanHomeContext(DbContextOptions<SultanHomeContext> options) : base(options) { }

        public DbSet<Category> Category { get; set; }
        public DbSet<Product> Product { get; set; }
        public DbSet<Customer> Customer { get; set; }
        public DbSet<Order> Order { get; set; }
        public DbSet<OrderDetail> OrderDetail { get; set; }
        public DbSet<User> User { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            string cs = string.Empty;
            try
            {
                var configuration = new ConfigurationBuilder().
                    SetBasePath(Directory.GetCurrentDirectory()).
                    AddJsonFile("appsettings.json").
                    Build();
                cs = configuration.GetConnectionString("SultanHomeDBCS");
            }
            catch (Exception ex)
            {
                cs = System.Configuration.ConfigurationManager.ConnectionStrings["SultanHomeDBCS"]?.ConnectionString;
            }
            optionsBuilder.UseSqlServer(cs);
        }

    }
}
