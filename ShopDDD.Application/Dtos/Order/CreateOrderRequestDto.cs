using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopDDD.Application.Dtos.Order
{
    public class CreateOrderRequestDto
    {
        public int CustomerId { get; set; }

        public int AddressId { get; set; }

        public List<CreateOrderItemRequestDto> Items { get; set; } = [];
    }
}
