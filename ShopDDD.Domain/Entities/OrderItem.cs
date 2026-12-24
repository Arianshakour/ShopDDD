using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopDDD.Domain.Entities
{
    public class OrderItem
    {
        public int Id { get; private set; }

        public int ProductId { get; private set; }

        public string ProductName { get; private set; } = string.Empty;

        public decimal UnitPrice { get; private set; }

        public int Quantity { get; private set; }

        public decimal TotalPrice => UnitPrice * Quantity;
        //مقدار ذخیره‌شده نیست؛ یک Property محاسباتی است (Computed Property).
        //یعنی در دیتابیس این فیلد را نداریم

        private OrderItem()
        {
        }

        private OrderItem(
            int productId,
            string productName,
            decimal unitPrice,
            int quantity)
        {
            ProductId = productId;
            ProductName = productName;
            UnitPrice = unitPrice;
            Quantity = quantity;
        }

        public static OrderItem Create(
            int productId,
            string productName,
            decimal unitPrice,
            int quantity)
        {
            if (productId <= 0)
                throw new ArgumentException("Invalid product ID.");

            if (string.IsNullOrWhiteSpace(productName))
                throw new ArgumentException("Product name is required.");

            if (unitPrice <= 0)
                throw new ArgumentException("Price must be greater than zero.");

            if (quantity <= 0)
                throw new ArgumentException("Quantity must be greater than zero.");

            return new OrderItem(productId, productName, unitPrice, quantity);
        }

        public void ChangeQuantity(int quantity)
        {
            if (quantity <= 0)
                throw new ArgumentException("Quantity must be greater than zero.");

            Quantity = quantity;
        }
    }
}
