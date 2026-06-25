using Microsoft.AspNetCore.Mvc;
using SultanHome.Entity;
using SultanHome.Entity.Dto;
using SultanHome.Service;

namespace SultanHome.API.Controllers.Client
{
    public class ProductController : BaseController
    {

        [HttpGet]
        public List<Product> GetProducts()
        {
            return ProductService.Instance.GetAllForSite();
        }

        [HttpGet("GetById/{id}")]
        public Product GetById(int id)
        {
            return ProductService.Instance.GetById(id);
        }

        [HttpPost("GetProductsByCart")]
        public List<Product> GetProductsByCart(List<CartItem> items)
        {
            return ProductService.Instance.GetProductsByCart(items);
        }
    }
}
