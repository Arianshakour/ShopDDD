using ShopDDD.Application.Dtos.Order;
using ShopDDD.Application.Interfaces;
using ShopDDD.Domain.Common;
using ShopDDD.Domain.Entities;
using ShopDDD.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopDDD.Application.Services.Order
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IProductRepository _productRepository;
        private readonly ICustomerRepository _customerRepository;

        public OrderService(IOrderRepository orderRepository,IProductRepository productRepository,
            ICustomerRepository customerRepository)
        {
            _orderRepository = orderRepository;
            _productRepository = productRepository;
            _customerRepository = customerRepository;
        }

        public Result Create(CreateOrderRequestDto request)
        {
            if (request.Items == null || request.Items.Count == 0)
            {
                return new Result
                {
                    IsSuccess = false,
                    Message = "Order must have at least one item."
                };
            }

            var customer = _customerRepository.GetById(request.CustomerId);

            if (customer == null)
            {
                return new Result
                {
                    IsSuccess = false,
                    Message = "Customer not found."
                };
            }

            var address = customer.GetAddress(request.AddressId);

            if (address == null)
            {
                return new Result
                {
                    IsSuccess = false,
                    Message = "Address not found."
                };
            }

            var shippingAddress = ShippingAddress.Create(
                address.City,
                address.Street,
                address.PostalCode);

            var order = ShopDDD.Domain.Entities.Order.Create(customer.Id, shippingAddress);

            foreach (var item in request.Items)
            {
                var product = _productRepository.GetById(item.ProductId);

                if (product == null)
                    return new Result
                    {
                        IsSuccess = false,
                        Message = "Product not found."
                    };

                order.AddItem(
                    product.Id,
                    product.Name,
                    product.Price,
                    item.Quantity);
            }

            _orderRepository.Add(order);
            _orderRepository.SaveChanges();

            return new Result
            {
                IsSuccess = true,
                Message = "Order created successfully.",
                Data = order.Id
            };
        }
    }
}
