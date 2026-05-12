using SultanHome.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SultanHome.DataAccess
{
    public class CustomerRepository : IRepository<Customer>
    {
        private static CustomerRepository _instance;

        public static CustomerRepository Instance
        {
            get
            {
                if (_instance == null)
                    _instance = new CustomerRepository();
                return _instance;
            }
        }

        public bool Delete(Customer entity)
        {
            throw new NotImplementedException();
        }

        public List<Customer> GetAll()
        {
            using (SultanHomeContext ctx = new SultanHomeContext())
            {
                return ctx.Customer.ToList();
            }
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
