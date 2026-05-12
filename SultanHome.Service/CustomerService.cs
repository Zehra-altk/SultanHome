using SultanHome.DataAccess;
using SultanHome.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SultanHome.Service
{
    public class CustomerService : IService<Customer>
    {
        private static CustomerService _instance;

        public static CustomerService Instance
        {
            get
            {
                if (_instance == null)
                    _instance = new CustomerService();
                return _instance;
            }
        }

        public bool Delete(Customer entity)
        {
            throw new NotImplementedException();
        }

        public List<Customer> GetAll()
        {
            return CustomerRepository.Instance.GetAll();
        }

        public Customer GetById(int id)
        {
            throw new NotImplementedException();
        }

        public bool Insert(Customer entity)
        {
            throw new NotImplementedException();
        }

        public bool Update(Customer entity)
        {
            throw new NotImplementedException();
        }
    }
}
