using ShopDDD.Application.Dtos.OrderItem;
using ShopDDD.Application.Dtos.ShippingAddress;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopDDD.Application.Dtos.Order
{
    public class OrderResponseDto
    {
        public int Id { get; set; }

        public int CustomerId { get; set; }

        public string Status { get; set; } = string.Empty;

        public decimal TotalAmount { get; set; }

        public DateTime CreatedAt { get; set; }

        public ShippingAddressResponseDto ShippingAddress { get; set; } = null!;

        public List<OrderItemResponseDto> Items { get; set; } = [];
    }
}
