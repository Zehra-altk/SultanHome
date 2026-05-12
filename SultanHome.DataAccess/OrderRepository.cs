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
    public class OrderRepository : IRepository<Order>
    {
        private static OrderRepository _instance;

        public static OrderRepository Instance
        {
            get
            {
                if (_instance is null)
                    _instance = new OrderRepository();
                return _instance;
            }
        }

        public bool Delete(Order entity)
        {
            throw new NotImplementedException();
        }

        public List<Order> GetAll()
        {
            using (SultanHomeContext context = new SultanHomeContext())
            {
                return context.Order.Include(o => o.Customer).Select(o => new Order
                {
                    Id = o.Id,
                    CustomerId = o.CustomerId,
                    OrderDate = o.OrderDate,
                    TotalAmount = o.TotalAmount,
                    Customer = new Customer
                    {
                        Id = o.Customer.Id,
                        Name = o.Customer.Name,
                        SurName = o.Customer.SurName,
                        Email = o.Customer.Email
                    }
                }).ToList();
            }
        }

        public Order GetById(int id)
        {
            throw new NotImplementedException();
        }

        public bool Insert(Order entity)
        {
            using (SultanHomeContext context = new SultanHomeContext())
            {
                context.Order.Add(entity);
                return context.SaveChanges() > 0;
            }
        }

        public bool Update(Order entity)
        {
            throw new NotImplementedException();
        }

        public List<OrderDto> GetOrders()
        {
            using (SultanHomeContext ctx = new SultanHomeContext())
            {
                return ctx.Order.Include(x => x.Customer)
                                .Select(x => new OrderDto
                                {
                                    Id = x.Id,
                                    CustomerName = x.Customer.FullName,
                                    OrderDate = x.OrderDate,
                                    TotalAmount = x.TotalAmount
                                }).ToList();
            }
        }
    }
}
