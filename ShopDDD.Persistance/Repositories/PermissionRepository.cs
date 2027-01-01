using ShopDDD.Application.Interfaces;
using ShopDDD.Domain.Entities;
using ShopDDD.Persistance.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopDDD.Persistance.Repositories
{
    public class PermissionRepository : IPermissionRepository
    {
        private readonly ShopDbContext _context;
        public PermissionRepository(ShopDbContext context)
        {
            _context = context;
        }

        public Permission? GetById(int id)
        {
            return _context.Permissions.FirstOrDefault(x => x.Id == id);
        }

        public List<Permission> GetAll()
        {
            return _context.Permissions.ToList();
        }

        public List<Permission> GetByIds(List<int> ids)
        {
            return _context.Permissions.Where(x => ids.Contains(x.Id)).ToList();
        }

        public bool ExistsByName(string name)
        {
            return _context.Permissions.Any(x => x.Name == name);
        }

        public void Add(Permission permission)
        {
            _context.Permissions.Add(permission);
        }

        public void Delete(Permission permission)
        {
            _context.Permissions.Remove(permission);
        }

        public void SaveChanges()
        {
            _context.SaveChanges();
        }
    }
}
