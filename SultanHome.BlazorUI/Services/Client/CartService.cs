using Microsoft.JSInterop;
using SultanHome.Entity.Dto;
using System.Text.Json;
using System.Threading.Tasks;

namespace SultanHome.BlazorUI.Services.Client
{
    public class CartService
    {
        private readonly IJSRuntime _jsRuntime;

        public CartService(IJSRuntime jsRuntime)
        {
            _jsRuntime = jsRuntime;
        }

        private async Task<bool> WriteToStorageAsync(List<CartItem> items, string message)
        {
            try
            {
                string cartContent = JsonSerializer.Serialize(items);
                await _jsRuntime.InvokeVoidAsync("localStorage.setItem", "cart", cartContent);
                await _jsRuntime.InvokeVoidAsync("alert", message);
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public async Task AddToCartAsync(CartItem ci)
        {
            //Sepete ekleme işlemleri yapılacak.
            List<CartItem> items = await GetCartItemsAsync();
            CartItem? existingItem = items.FirstOrDefault(x => x.ProductId == ci.ProductId);
            if (existingItem != null)
            {
                existingItem.Quantity++;
            }
            else
            {
                items.Add(ci);
            }
            await WriteToStorageAsync(items, "Ürün sepete eklendi.");
        }

        public async Task<List<CartItem>> GetCartItemsAsync()
        {
            string cartContent = await _jsRuntime.InvokeAsync<string>("localStorage.getItem", "cart");
            if (!string.IsNullOrEmpty(cartContent))
            {
                List<CartItem>? items = JsonSerializer.Deserialize<List<CartItem>>(cartContent);
                return items ?? new();
            }
            else
            {
                return new();
            }
        }

        public async Task<bool> RemoveToCartAsync(CartItem ci)
        {
            try
            {
                List<CartItem> items = await GetCartItemsAsync();
                CartItem? existingItem = items.FirstOrDefault(x => x.ProductId == ci.ProductId);
                if (existingItem != null)
                {
                    items.Remove(existingItem);
                    return await WriteToStorageAsync(items, "Ürün sepetten kaldırılmıştır!");
                }
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public async Task<bool> UpdateQuantityAsync(CartItem ci)
        {
            List<CartItem> items = await GetCartItemsAsync();
            CartItem? existingItem = items.FirstOrDefault(x => x.ProductId == ci.ProductId);
            if (existingItem != null)
            {
                existingItem.Quantity = ci.Quantity;
                return await WriteToStorageAsync(items, "Ürün miktarı güncellenmiştir!");
            }
            return false;
        }

        public async Task<bool> ClearCartAsync()
        {
            try
            {
                bool confirmResult = await _jsRuntime.InvokeAsync<bool>("confirm", "Sepeti temizlemek istediğinize emin misiniz?");
                if (!confirmResult)
                    return false;

                await _jsRuntime.InvokeVoidAsync("localStorage.removeItem", "cart");
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
    }
}
