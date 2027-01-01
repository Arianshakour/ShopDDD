using Microsoft.EntityFrameworkCore;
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
    public class RoleRepository : IRoleRepository
    {
        private readonly ShopDbContext _context;
        public RoleRepository(ShopDbContext context)
        {
            _context = context;
        }

        public Role? GetById(int id)
        {
            return _context.Roles.Include(x => x.Permissions)
                .FirstOrDefault(x => x.Id == id);
        }

        public List<Role> GetAll()
        {
            return _context.Roles.Include(x => x.Permissions).ToList();
        }

        public bool ExistsByName(string name)
        {
            return _context.Roles.Any(x => x.Name == name);
        }

        public void Add(Role role)
        {
            _context.Roles.Add(role);
        }

        public void Delete(Role role)
        {
            _context.Roles.Remove(role);
        }

        public void SaveChanges()
        {
            _context.SaveChanges();
        }
    }
}
