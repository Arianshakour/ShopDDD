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
    public class UserRepository : IUserRepository
    {
        private readonly ShopDbContext _context;
        public UserRepository(ShopDbContext context)
        {
            _context = context;
        }

        public User? GetById(int id)
        {
            return _context.Users.Include(x => x.Roles)
                .FirstOrDefault(x => x.Id == id);
        }

        public User? GetByUsername(string username)
        {
            return _context.Users.Include(x => x.Roles)
                .FirstOrDefault(x => x.Username == username);
        }

        public List<User> GetAll()
        {
            return _context.Users.Include(x => x.Roles).ToList();
        }

        public bool ExistsByUsername(string username)
        {
            return _context.Users.Any(x => x.Username == username);
        }

        public void Add(User user)
        {
            _context.Users.Add(user);
        }

        public void Delete(User user)
        {
            _context.Users.Remove(user);
        }

        public void SaveChanges()
        {
            _context.SaveChanges();
        }
    }
}
