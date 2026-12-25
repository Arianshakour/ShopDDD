using Microsoft.AspNetCore.Mvc;
using ShopDDD.Application.Dtos.Order;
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

        [HttpPost]
        public IActionResult Create(CreateOrderRequestDto request)
        {
            var result = _orderService.Create(request);

            if (!result.IsSuccess)
                return BadRequest(result);

            return Ok(result);
        }
    }
}
