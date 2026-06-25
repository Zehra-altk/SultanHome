using System.Text.Json.Serialization;

namespace SultanHome.Entity.Dto
{
    public class CartItem
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }

        [JsonIgnore]
        public Product? Product { get; set; }

        [JsonIgnore]
        public decimal TotalPrice => Product != null ? Product.SalesPrice * Quantity : 0;
    }
}
