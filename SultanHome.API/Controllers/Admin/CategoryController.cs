using Microsoft.AspNetCore.Mvc;
using SultanHome.Entity;
using SultanHome.Service;

namespace SultanHome.API.Controllers
{
    public class CategoryController : AdminBaseController
    {
        [HttpGet]
        public List<Category> GetCategories()
        {
            return CategoryService.Instance.GetAll();
        }

        [HttpPost]
        public bool AddCategory(Category ctg)
        {
            return CategoryService.Instance.Insert(ctg);
        }

        [HttpPut]
        public bool UpdateCategory(Category ctg)
        {
            return CategoryService.Instance.Update(ctg);
        }

        [HttpDelete("{id}")]
        public bool DeleteCategory(int id)
        {
            var category = CategoryService.Instance.GetById(id);
            if (category == null)
                return false;
            return CategoryService.Instance.Delete(category);
        }
    }
}
