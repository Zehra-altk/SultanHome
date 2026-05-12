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
    public class OrderDetailService : IService<OrderDetail>
    {
        private static OrderDetailService _instance;

       public static OrderDetailService Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new OrderDetailService();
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
            return OrderDetailRepository.Instance.GetAll();
        }

        public OrderDetail GetById(int id)
        {
            throw new NotImplementedException();
        }

        public bool Insert(OrderDetail entity)
        {
            bool sonuc = OrderDetailRepository.Instance.Insert(entity);
            if (sonuc)
            {
                ProductService.Instance.ReduceStock(entity.ProductId, entity.Quantity);
            }
            return sonuc;
        }

        public bool Update(OrderDetail entity)
        {
            throw new NotImplementedException();
        }

        public List<OrderDetailDto> GetOrderDetail(int orderId)
        {
            return OrderDetailRepository.Instance.GetOrderDetails(orderId);
        }
    }
}
