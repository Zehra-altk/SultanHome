using SultanHome.BlazorUI.Tools;
using SultanHome.Entity;
using System.Net.Http.Headers;

namespace SultanHome.BlazorUI.Services.Admin
{
    public class ProductsService
    {
        private readonly AdminBaseService _baseService;

        public ProductsService(AdminBaseService service)
        {
            _baseService = service;
        }

        public async Task<List<Product>> GetProducts()
        {
            List<Product> products = await _baseService.HttpClient.GetFromJsonAsync<List<Product>>("admin/product");
            return products;
        }

        public async Task<bool> AddProduct(Product prd)
        {
            HttpResponseMessage sonuc = await _baseService.HttpClient.PostAsJsonAsync("admin/product", prd);
            if (sonuc.StatusCode != System.Net.HttpStatusCode.OK)
            {
                return false;
            }
            else
            {
                bool islemSonucu = await sonuc.Content.ReadFromJsonAsync<bool>();
                return islemSonucu;
            }
        }

        public async Task<bool> DeleteProduct(Product prd)
        {
            bool sonuc = await _baseService.HttpClient.DeleteFromJsonAsync<bool>($"admin/product/{prd.Id}");
            return sonuc;
        }

        public async Task<bool> UpdateProduct(Product prd)
        {
            HttpResponseMessage message = await _baseService.HttpClient.PutAsJsonAsync("admin/product", prd);
            if (message.StatusCode != System.Net.HttpStatusCode.OK)
            {
                return false;
            }
            else
            {
                bool islemSonucu = await message.Content.ReadFromJsonAsync<bool>();
                return islemSonucu;
            }
        }

    }
}
