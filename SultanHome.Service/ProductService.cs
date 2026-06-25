using SultanHome.DataAccess;
using SultanHome.Entity;
using SultanHome.Entity.Dto;
using SultanHome.Tools;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SultanHome.Service
{
    public class ProductService : IService<Product>
    {
        private static ProductService _instance;

        public static ProductService Instance
        {
            get
            {
                if (_instance == null)
                    _instance = new ProductService();
                return _instance;
            }
        }

        public bool Delete(Product entity)
        {
            return ProductRepository.Instance.Delete(entity);
        }

        public List<Product> GetAll()
        {
            List<Product> products = ProductRepository.Instance.GetAll();
            foreach (Product prd in products)
            {
                prd.ImageForWeb = FileServer.GetProductFileByByteArray(prd.Id);
            }
            return products;
        }

        public List<Product> GetAllForSite()
        {
            List<Product> products = ProductRepository.Instance.GetAllForSite();
            foreach (Product prd in products)
            {
                prd.ImageForWeb = FileServer.GetProductFileByByteArray(prd.Id);
            }
            return products;
        }

        public Product GetById(int id)
        {
            Product prd = ProductRepository.Instance.GetById(id);
            if (prd != null)
            {
                prd.ImageForWeb = FileServer.GetProductFileByByteArray(prd.Id);
            }
            return prd;
        }

        public bool Insert(Product entity)
        {
            bool sonuc = ProductRepository.Instance.Insert(entity);
            if (sonuc)
            {
                if (!string.IsNullOrEmpty(entity.Image))
                {
                    FileServer.SaveProductFile(entity.Id, entity.Name, entity.Image);
                }
                else if (entity.ImageForWeb != null)
                {
                    FileServer.SaveProductFile(entity.Id, entity.Name, entity.ImageForWeb);
                }
            }
            return sonuc;
        }

        public bool Update(Product entity)
        {
            bool sonuc = ProductRepository.Instance.Update(entity);
            if (sonuc)
            {
                string oldFilePath = FileServer.GetProductFilePath(entity.Id);
                if (File.Exists(oldFilePath))
                {
                    File.Delete(oldFilePath);
                }
                if (!string.IsNullOrEmpty(entity.Image))
                {
                    FileServer.SaveProductFile(entity.Id, entity.Name, entity.Image);
                }
                else if (entity.ImageForWeb != null)
                {
                    FileServer.SaveProductFile(entity.Id, entity.Name, entity.ImageForWeb);
                }
            }
            return sonuc;
        }

        public bool ReduceStock(int productId, int quantity)
        {
            Product prd = ProductRepository.Instance.GetById(productId);
            prd.Stock -= quantity;
            bool sonuc = ProductRepository.Instance.Update(prd);
            if (sonuc)
            {
                //History'e yazma işlemleri burada yapılabilir.
            }
            return sonuc;
        }

        public List<Product> GetProductsByCart(List<CartItem> items)
        {
            List<Product> products = new List<Product>();
            foreach (CartItem ci in items)
            {
                Product prd = GetById(ci.ProductId);
                if (prd != null)
                {
                    products.Add(prd);
                }
            }
            return products;
        }
    }
}
