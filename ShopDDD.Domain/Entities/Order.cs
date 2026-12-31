using ShopDDD.Domain.Enums;
using ShopDDD.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopDDD.Domain.Entities
{
    public class Order
    {
        private readonly List<OrderItem> _items = [];

        public int Id { get; private set; }

        public int CustomerId { get; private set; }

        public ShippingAddress ShippingAddress { get; private set; } = null!;

        public OrderStatus Status { get; private set; }

        public decimal TotalAmount => _items.Sum(x => x.TotalPrice);
        //مقدار ذخیره‌شده نیست؛ یک Property محاسباتی است (Computed Property).
        //یعنی در دیتابیس این فیلد را نداریم

        public IReadOnlyCollection<OrderItem> Items => _items.AsReadOnly();

        public DateTime CreatedAt { get; private set; }

        private Order()
        {
        }

        private Order(int customerId, ShippingAddress shippingAddress)
        {
            CustomerId = customerId;
            ShippingAddress = shippingAddress;
            Status = OrderStatus.Pending;
            CreatedAt = DateTime.UtcNow;
        }

        public static Order Create(int customerId, ShippingAddress shippingAddress)
        {
            if (customerId <= 0)
                throw new ArgumentException("Invalid customer ID.");

            ArgumentNullException.ThrowIfNull(shippingAddress);

            return new Order(customerId, shippingAddress);
        }

        public void AddItem(
            int productId,
            string productName,
            decimal unitPrice,
            int quantity)
        {
            if (Status != OrderStatus.Pending)
                throw new InvalidOperationException("Order cannot be changed.");

            var item = _items.FirstOrDefault(x => x.ProductId == productId);

            if (item != null)
            {
                item.ChangeQuantity(item.Quantity + quantity);
                return;
            }

            item = OrderItem.Create(
                productId,
                productName,
                unitPrice,
                quantity);

            _items.Add(item);
        }

        public void ChangeItemQuantity(int itemId, int quantity)
        {
            if (Status != OrderStatus.Pending)
                throw new InvalidOperationException("Order cannot be changed.");

            var item = _items.FirstOrDefault(x => x.Id == itemId);

            if (item == null)
                throw new InvalidOperationException("Order item not found.");

            item.ChangeQuantity(quantity);
        }

        public void RemoveItem(int itemId)
        {
            if (Status != OrderStatus.Pending)
                throw new InvalidOperationException("Order cannot be changed.");

            var item = _items.FirstOrDefault(x => x.Id == itemId);

            if (item == null)
                throw new InvalidOperationException("Order item not found.");

            _items.Remove(item);

            if (_items.Count == 0)
                Status = OrderStatus.Cancelled;
        }

        public void Pay()
        {
            if (Status != OrderStatus.Pending)
                throw new InvalidOperationException("Order cannot be paid.");

            if (_items.Count == 0)
                throw new InvalidOperationException("Order has no items.");

            Status = OrderStatus.Paid;
        }

        public void Cancel()
        {
            if (Status != OrderStatus.Pending)
                throw new InvalidOperationException("Order cannot be cancelled.");

            Status = OrderStatus.Cancelled;
        }
    }
}
