using SultanHome.Entity;

namespace SultanHome.BlazorUI.Services.Client
{
    public class CategoryClientService
    {
        private readonly HttpClient _client;

        public CategoryClientService(IHttpClientFactory factory)
        {
            _client = factory.CreateClient("api");
        }

        public async Task<List<Category>?> GetCategoriesAsync()
        {
            List<Category>? categories = await _client.GetFromJsonAsync<List<Category>>("category");
            return categories;
        }
    }
}
