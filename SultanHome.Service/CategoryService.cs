using SultanHome.DataAccess;
using SultanHome.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SultanHome.Service
{
    public class CategoryService : IService<Category>
    {
        private static CategoryService _instance;

        public static CategoryService Instance
        {
            get
            {
                if (_instance == null)
                    _instance = new CategoryService();
                return _instance;
            }
        }

        public bool Delete(Category entity)
        {
            return CategoryRepository.Instance.Delete(entity);
        }

        public List<Category> GetAll()
        {
            return CategoryRepository.Instance.GetAll();
        }

        public Category GetById(int id)
        {
            return CategoryRepository.Instance.GetById(id);
        }

        public bool Insert(Category entity)
        {
            return CategoryRepository.Instance.Insert(entity);
        }

        public bool Update(Category entity)
        {
            throw new NotImplementedException();
        }
    }
}
