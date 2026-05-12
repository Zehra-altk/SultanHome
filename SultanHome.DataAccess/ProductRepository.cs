using Microsoft.EntityFrameworkCore;
using SultanHome.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SultanHome.DataAccess
{
    public class ProductRepository : IRepository<Product>
    {
        private static ProductRepository _instance;

        public static ProductRepository Instance
        {
            get
            {
                if (_instance == null)
                    _instance = new ProductRepository();
                return _instance;
            }
        }

        public bool Delete(Product entity)
        {
            using (SultanHomeContext ctx = new SultanHomeContext())
            {
                ctx.Product.Remove(entity);
                int sonuc = ctx.SaveChanges();
                return sonuc > 0;
            }
        }

        public List<Product> GetAll()
        {
            using (SultanHomeContext ctx = new SultanHomeContext())
            {
                return ctx.Product
                      .Include(x => x.Category)
                      .Select(x => new Product()
                      {
                          Id = x.Id,
                          Name = x.Name,
                          Description = x.Description,
                          SalesPrice = x.SalesPrice,
                          Stock = x.Stock,
                          CategoryId = x.CategoryId,
                          CategoryName = x.Category.Name
                      }).ToList();
            }
        }

        public List<Product> GetAllForSite()
        {
             using (SultanHomeContext ctx = new SultanHomeContext())
            {
                return ctx.Product
                      .Include(x => x.Category)
                      .Select(x => new Product()
                      {
                          Id = x.Id,
                          Name = x.Name,
                          SalesPrice = x.SalesPrice,
                      }).ToList();
            }
        }

        public Product GetById(int id)
        {
            using (SultanHomeContext ctx = new SultanHomeContext())
            {
                return ctx.Product.Find(id);
            }
        }

        public bool Insert(Product entity)
        {
            using (SultanHomeContext ctx = new SultanHomeContext())
            {
                ctx.Product.Add(entity);
                int sonuc = ctx.SaveChanges();
                return sonuc > 0;
            }
        }

        public bool Update(Product entity)
        {
            using (SultanHomeContext ctx = new SultanHomeContext())
            {
                ctx.Product.Update(entity);
                int sonuc = ctx.SaveChanges();
                return sonuc > 0;
            }
        }
    }
}
