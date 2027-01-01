using Microsoft.AspNetCore.Mvc;
using ShopDDD.Application.Dtos.Customer;
using ShopDDD.Application.Services.Customer;

namespace ShopDDD.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CustomerController : ControllerBase
    {
        private readonly ICustomerService _customerService;
        public CustomerController(ICustomerService customerService)
        {
            _customerService = customerService;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var result = _customerService.GetAll();

            return Ok(result);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var result = _customerService.GetById(id);

            if (!result.IsSuccess)
                return NotFound(result);

            return Ok(result);
        }

        [HttpPost]
        public IActionResult Create(CreateCustomerRequestDto request)
        {
            var result = _customerService.Create(request);

            if (!result.IsSuccess)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, UpdateCustomerRequestDto request)
        {
            var result = _customerService.Update(id, request);

            if (!result.IsSuccess)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var result = _customerService.Delete(id);

            if (!result.IsSuccess)
                return NotFound(result);

            return Ok(result);
        }

        [HttpPost("{customerId}/addresses")]
        public IActionResult AddAddress(int customerId, AddAddressRequestDto request)
        {
            var result = _customerService.AddAddress(customerId, request);

            if (!result.IsSuccess)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpPut("{customerId}/addresses/{addressId}")]
        public IActionResult UpdateAddress(int customerId,int addressId,UpdateAddressRequestDto request)
        {
            var result = _customerService.UpdateAddress(customerId,addressId,request);

            if (!result.IsSuccess)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpDelete("{customerId}/addresses/{addressId}")]
        public IActionResult RemoveAddress(int customerId, int addressId)
        {
            var result = _customerService.RemoveAddress(customerId, addressId);

            if (!result.IsSuccess)
                return BadRequest(result);

            return Ok(result);
        }
    }
}
