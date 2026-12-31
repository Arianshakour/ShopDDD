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
    public class OrderRepository : IOrderRepository
    {
        private readonly ShopDbContext _context;

        public OrderRepository(ShopDbContext context)
        {
            _context = context;
        }

        public void Add(Order order)
        {
            _context.Orders.Add(order);
        }

        public Order? GetById(int id)
        {
            return _context.Orders.Include(x => x.Items).FirstOrDefault(x => x.Id == id);
        }

        public void Delete(Order order)
        {
            _context.Orders.Remove(order);
        }

        public void SaveChanges()
        {
            _context.SaveChanges();
        }
    }
}
