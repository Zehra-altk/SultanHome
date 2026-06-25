using SultanHome.Entity;
using SultanHome.Entity.Dto;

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

        public async Task<Product?> GetProduct(string id)
        {
            Product? prd = await _httpClient.GetFromJsonAsync<Product>($"product/GetById/{id}");
            return prd;
        }

        public async Task<List<CartItem>?> GetProductsByCartAsync(List<CartItem> items)
        {
            HttpResponseMessage result = await _httpClient.PostAsJsonAsync<List<CartItem>>("product/GetProductsByCart", items);
            if (result.StatusCode == System.Net.HttpStatusCode.OK)
            {
                List<Product>? products = await result.Content.ReadFromJsonAsync<List<Product>>();
                foreach (CartItem ci in items)
                {
                    Product? prd = products.FirstOrDefault(x => x.Id == ci.ProductId);
                    if (prd != null)
                        ci.Product = prd;
                }
                return items;
            }
            else
            {
                throw new Exception("Ürünler alınırken bir hata oluştu.");
            }
        }
    }
}
