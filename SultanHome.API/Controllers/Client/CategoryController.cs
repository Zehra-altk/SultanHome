using Microsoft.AspNetCore.Mvc;
using SultanHome.Entity;
using SultanHome.Service;

namespace SultanHome.API.Controllers.Client
{
    public class CategoryController : BaseController
    {
        public List<Category> GetCategories()
        {
            return CategoryService.Instance.GetAll();
        }
    }
}
