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
    public class CustomerRepository : ICustomerRepository
    {
        private readonly ShopDbContext _context;

        public CustomerRepository(ShopDbContext context)
        {
            _context = context;
        }
        public Customer? GetById(int id)
        {
            return _context.Customers.Include(x => x.Addresses).FirstOrDefault(x => x.Id == id);
        }
        public List<Customer> GetAll()
        {
            return _context.Customers.Include(x => x.Addresses).ToList();
        }
        public void Add(Customer customer)
        {
            _context.Customers.Add(customer);
        }

        public void Delete(Customer customer)
        {
            _context.Customers.Remove(customer);
        }

        public void SaveChanges()
        {
            _context.SaveChanges();
        }
    }
}
