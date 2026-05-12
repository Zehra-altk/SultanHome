using SultanHome.BlazorUI.Tools;
using SultanHome.Entity;
using System.Net.Http.Headers;

namespace SultanHome.BlazorUI.Services.Admin
{
    public class CategoryService
    {
        private readonly AdminBaseService _baseService;

        public CategoryService(AdminBaseService service)
        {
            _baseService = service;
        }

        public async Task<List<Category>> GetCategories()
        {
            List<Category> categories = await _baseService.HttpClient.GetFromJsonAsync<List<Category>>("admin/category");
            return categories;
        }
    }
}
