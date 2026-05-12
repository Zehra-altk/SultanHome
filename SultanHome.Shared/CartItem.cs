using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SultanHome.Shared
{
    public class CartItem
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public string Description { get; set; }
        public decimal SalesPrice { get; set; }
        public int Quantity { get; set; }

        public decimal ProductTotal => SalesPrice * Quantity;
    }
}
