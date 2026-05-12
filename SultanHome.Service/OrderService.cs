using SultanHome.DataAccess;
using SultanHome.Entity;
using SultanHome.Entity.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SultanHome.Service
{
    public class OrderService : IService<Order>
    {
        private static OrderService _instance;

        public static OrderService Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new OrderService();
                }
                return _instance;
            }
        }

        public bool Delete(Order entity)
        {
            throw new NotImplementedException();
        }

        public List<Order> GetAll()
        {
            return OrderRepository.Instance.GetAll();
        }

        public Order GetById(int id)
        {
            throw new NotImplementedException();
        }

        public bool Insert(Order entity)
        {
            return OrderRepository.Instance.Insert(entity);
        }

        public bool Update(Order entity)
        {
            throw new NotImplementedException();
        }

        public bool CompleteOrder(Order ord, List<OrderDetail> ordDetails)
        {
            bool orderSonuc = Insert(ord);
            if (orderSonuc)
            {
                foreach(OrderDetail dtl in ordDetails)
                {
                    dtl.OrderId = ord.Id;
                    bool detailSonuc = OrderDetailService.Instance.Insert(dtl);
                }
            }
            return orderSonuc;
        }

        public List<OrderDto> GetOrders()
        {
            return OrderRepository.Instance.GetOrders();
        }
    }
}
