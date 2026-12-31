using ShopDDD.Application.Dtos.Order;
using ShopDDD.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopDDD.Application.Services.Order
{
    public interface IOrderService
    {
        Result Create(CreateOrderRequestDto request);
        Result GetById(int id);
        Result ChangeItemQuantity(int orderId, int itemId, int quantity);
        Result RemoveItem(int orderId, int itemId);
        Result AddItem(int orderId, int productId, int quantity);
        Result Pay(int orderId);
        Result Cancel(int orderId);
        Result Delete(int orderId);
    }
}
