using ShopDDD.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopDDD.Application.Interfaces
{
    public interface IPermissionRepository
    {
        Permission? GetById(int id);
        List<Permission> GetAll();
        List<Permission> GetByIds(List<int> ids);
        bool ExistsByName(string name);

        void Add(Permission permission);
        void Delete(Permission permission);
        void SaveChanges();
    }
}
