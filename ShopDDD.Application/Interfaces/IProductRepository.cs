using ShopDDD.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopDDD.Application.Interfaces
{
    public interface IProductRepository
    {
        Product? GetById(int id);
        void SaveChanges();
        void Add(Product product);
        List<Product> GetAll();
        void Delete(Product product);
    }
}
