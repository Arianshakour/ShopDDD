using ShopDDD.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopDDD.Application.Interfaces
{
    public interface ICustomerRepository
    {
        Customer? GetById(int id);
        List<Customer> GetAll();
        void Add(Customer customer);
        void Delete(Customer customer);
        void SaveChanges();
    }
}
