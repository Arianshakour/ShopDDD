using Microsoft.AspNetCore.Mvc;
using ShopDDD.Application.Dtos.Order;
using ShopDDD.Application.Dtos.OrderItem;
using ShopDDD.Application.Services.Order;

namespace ShopDDD.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _orderService;

        public OrdersController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var result = _orderService.GetById(id);

            if (!result.IsSuccess)
                return NotFound(result);

            return Ok(result);
        }

        [HttpPost]
        public IActionResult Create(CreateOrderRequestDto request)
        {
            var result = _orderService.Create(request);

            if (!result.IsSuccess)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpPut("{orderId}/items/{itemId}")]
        public IActionResult ChangeItemQuantity(int orderId,int itemId,ChangeOrderItemQuantityRequestDto request)
        {
            var result = _orderService.ChangeItemQuantity(orderId,itemId,request.Quantity);

            if (!result.IsSuccess)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpDelete("{orderId}/items/{itemId}")]
        public IActionResult RemoveItem(int orderId, int itemId)
        {
            var result = _orderService.RemoveItem(orderId, itemId);

            if (!result.IsSuccess)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpPost("{orderId}/items")]
        public IActionResult AddItem(int orderId, AddOrderItemRequestDto request)
        {
            var result = _orderService.AddItem(orderId,request.ProductId,request.Quantity);

            if (!result.IsSuccess)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpPost("{orderId}/pay")]
        public IActionResult Pay(int orderId)
        {
            var result = _orderService.Pay(orderId);

            if (!result.IsSuccess)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpPost("{orderId}/cancel")]
        public IActionResult Cancel(int orderId)
        {
            var result = _orderService.Cancel(orderId);

            if (!result.IsSuccess)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpDelete("{orderId}")]
        public IActionResult Delete(int orderId)
        {
            var result = _orderService.Delete(orderId);

            if (!result.IsSuccess)
                return BadRequest(result);

            return Ok(result);
        }
    }
}
