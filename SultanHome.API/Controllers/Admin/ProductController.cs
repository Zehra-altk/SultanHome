using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SultanHome.Entity;
using SultanHome.Service;

namespace SultanHome.API.Controllers
{
    public class ProductController : AdminBaseController
    {
        [HttpGet]        
        public List<Product> GetProducts()
        {
            return ProductService.Instance.GetAll();
        }

        [HttpGet("productsForClient")]
        [AllowAnonymous]
        public List<Product> GetProductsForClient()
        {
            return ProductService.Instance.GetAll();
        }

        [HttpPost]
        public bool AddProduct(Product prd)
        {
            return ProductService.Instance.Insert(prd);
        }

        [HttpDelete("{id}")]
        public bool DeleteProduct(int id)
        {
            Product prd = ProductService.Instance.GetById(id);
            if (prd != null)
            {
                return ProductService.Instance.Delete(prd);
            }
            return false;
        }

        [HttpPut]
        public bool UpdateProduct(Product prd)
        {
            return ProductService.Instance.Update(prd);
        }
    }
}
