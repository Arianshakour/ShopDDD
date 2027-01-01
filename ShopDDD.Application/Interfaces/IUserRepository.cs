using ShopDDD.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopDDD.Application.Interfaces
{
    public interface IUserRepository
    {
        User? GetById(int id);
        User? GetByUsername(string username);
        List<User> GetAll();
        bool ExistsByUsername(string username);

        void Add(User user);
        void Delete(User user);
        void SaveChanges();
    }
}
