using SultanHome.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SultanHome.DataAccess
{
    public class CategoryRepository : IRepository<Category>
    {
        private static CategoryRepository _instance;
        public static CategoryRepository Instance
        {
            get
            {
                if (_instance == null)
                    _instance = new CategoryRepository();
                return _instance;
            }
        }

        public bool Delete(Category entity)
        {
            using (SultanHomeContext ctx = new SultanHomeContext())
            {
                ctx.Category.Remove(entity);
                int sonuc = ctx.SaveChanges();
                return sonuc > 0;
            }
        }

        public List<Category> GetAll()
        {
            using (SultanHomeContext ctx = new SultanHomeContext())
            {
                return ctx.Category.ToList();
            }
        }

        public Category GetById(int id)
        {
            using (SultanHomeContext ctx = new SultanHomeContext())
            {
                Category ctg = ctx.Category.Find(id);
                return ctg;
            }
        }

        public bool Insert(Category entity)
        {
            using (SultanHomeContext ctx = new SultanHomeContext())
            {
                ctx.Category.Add(entity);
                int sonuc = ctx.SaveChanges();
                return sonuc > 0;
            }
        }

        public bool Update(Category entity)
        {
            throw new NotImplementedException();
        }
    }
}
