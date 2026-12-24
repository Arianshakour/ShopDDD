using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopDDD.Domain.Entities
{
    public class Product
    {
        public int Id { get; private set; }

        public string Name { get; private set; } = string.Empty;

        public decimal Price { get; private set; }

        private Product()
        {
        }

        private Product(string name, decimal price)
        {
            Name = name;
            Price = price;
        }

        public static Product Create(string name, decimal price)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Product name is required.");

            if (price <= 0)
                throw new ArgumentException("Price must be greater than zero.");

            return new Product(name, price);
        }

        public void ChangePrice(decimal price)
        {
            if (price <= 0)
                throw new ArgumentException("Price must be greater than zero.");

            Price = price;
        }

        public void ChangeName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Product name is required.");

            Name = name;
        }
    }
}
