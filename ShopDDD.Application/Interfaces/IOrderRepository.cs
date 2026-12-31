using ShopDDD.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopDDD.Application.Interfaces
{
    public interface IOrderRepository
    {
        void Add(Order order);
        void SaveChanges();
        Order? GetById(int id);
        void Delete(Order order);
    }
}
