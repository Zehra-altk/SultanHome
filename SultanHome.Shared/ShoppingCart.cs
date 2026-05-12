using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SultanHome.Shared
{
    public static class ShoppingCart
    {
        static ShoppingCart()
        {
            Items = new List<CartItem>();
        }

        public static List<CartItem> Items { get; set; }

        public static void AddToCart(CartItem item)
        {
            CartItem? oldItem = Items.FirstOrDefault(x => x.ProductId == item.ProductId);
            if (oldItem is null)
            {
                //Demek ki bu ürün daha önce sepete eklenmemiş demektir.
                CartItem newItem = new CartItem();
                newItem.ProductId = item.ProductId;
                newItem.ProductName = item.ProductName;
                newItem.Description = item.Description;
                newItem.SalesPrice = item.SalesPrice;
                newItem.Quantity = 1;
                Items.Add(newItem);
            }
            else
            {
                oldItem.Quantity++;
            }
        }

        public static void RemoveItem(int productId)
        {
            Items.RemoveAll(x => x.ProductId == productId);
        }

        public static decimal ShoppingCartTotal => Items.Sum(x => x.ProductTotal);
    
    }
}
