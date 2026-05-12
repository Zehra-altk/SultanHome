using SultanHome.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SultanHome.DataAccess
{
    public class UserRepository : IRepository<User>
    {
        private static UserRepository _instance;

        public static UserRepository Instance
        {
            get
            {
                if (_instance is null)
                {
                    _instance = new UserRepository();
                }
                return _instance;
            }
        }

        public bool Delete(User entity)
        {
            throw new NotImplementedException();
        }

        public List<User> GetAll()
        {
            throw new NotImplementedException();
        }

        public User GetById(int id)
        {
            throw new NotImplementedException();
        }

        public bool Insert(User entity)
        {
            using (SultanHomeContext ctx = new SultanHomeContext())
            {
                ctx.User.Add(entity);
                return ctx.SaveChanges() > 0;
            }
        }

        public bool Update(User entity)
        {
            throw new NotImplementedException();
        }

        public User? GetByEmail(string email)
        {
            using (SultanHomeContext ctx = new SultanHomeContext())
            {
                return ctx.User.FirstOrDefault(x => x.Email == email);
            }
        }
    }
}
