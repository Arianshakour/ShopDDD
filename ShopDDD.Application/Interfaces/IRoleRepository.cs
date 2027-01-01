using ShopDDD.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopDDD.Application.Interfaces
{
    public interface IRoleRepository
    {
        Role? GetById(int id);
        List<Role> GetAll();
        bool ExistsByName(string name);

        void Add(Role role);
        void Delete(Role role);
        void SaveChanges();
    }
}
