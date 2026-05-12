using SultanHome.Entity;

namespace SultanHome.BlazorUI.Services.Client
{
    public class ProductClientService
    {
        private readonly HttpClient _httpClient;

        public ProductClientService(IHttpClientFactory factory)
        {
            _httpClient = factory.CreateClient("api");
        }

        public async Task<List<Product>?> GetProducts()
        {
            List<Product>? products = await _httpClient.GetFromJsonAsync<List<Product>>("product");
            return products;
        }
    }
}
