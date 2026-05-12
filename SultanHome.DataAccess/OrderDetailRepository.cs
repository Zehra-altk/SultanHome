using Microsoft.EntityFrameworkCore;
using SultanHome.Entity;
using SultanHome.Entity.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SultanHome.DataAccess
{
    public class OrderDetailRepository : IRepository<OrderDetail>
    {
        private static OrderDetailRepository _instance;

        public static OrderDetailRepository Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new OrderDetailRepository();
                }
                return _instance;
            }
        }

        public bool Delete(OrderDetail entity)
        {
            throw new NotImplementedException();
        }

        public List<OrderDetail> GetAll()
        {
            using (SultanHomeContext context = new SultanHomeContext())
            {
                return context.OrderDetail.Include(pr => pr.Product).Select(od => new OrderDetail
                {
                    Id = od.Id,
                    OrderId = od.OrderId,
                    ProductId = od.ProductId,
                    Quantity = od.Quantity,
                    Product = new Product
                    {
                        Id = od.Product.Id,
                        Name = od.Product.Name,
                        SalesPrice = od.Product.SalesPrice
                    }
                }).ToList();
            }
        }

        public OrderDetail GetById(int id)
        {
            throw new NotImplementedException();
        }

        public bool Insert(OrderDetail entity)
        {
            using (SultanHomeContext context = new SultanHomeContext())
            {
                context.OrderDetail.Add(entity);
                return context.SaveChanges() > 0;
            }
        }

        public bool Update(OrderDetail entity)
        {
            throw new NotImplementedException();
        }

        public List<OrderDetailDto> GetOrderDetails(int orderId)
        {
            using (SultanHomeContext ctx = new SultanHomeContext())
            {
                return ctx.OrderDetail.Where(x => x.OrderId == orderId)
                                      .Include(x => x.Product)
                                      .Select(x => new OrderDetailDto()
                                      {
                                          ProductName = x.Product.Name,
                                          Quantity = x.Quantity
                                      }).ToList();
            }
        }
    }
}
