using ShopDDD.Application.Dtos.Order;
using ShopDDD.Application.Dtos.OrderItem;
using ShopDDD.Application.Dtos.ShippingAddress;
using ShopDDD.Application.Interfaces;
using ShopDDD.Domain.Common;
using ShopDDD.Domain.Entities;
using ShopDDD.Domain.Enums;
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

        public Result GetById(int id)
        {
            var order = _orderRepository.GetById(id);

            if (order == null)
                return ResultHelper.Failure("Order not found.");

            var response = new OrderResponseDto
            {
                Id = order.Id,
                CustomerId = order.CustomerId,
                Status = order.Status.ToString(),
                TotalAmount = order.TotalAmount,
                CreatedAt = order.CreatedAt,

                ShippingAddress = new ShippingAddressResponseDto
                {
                    City = order.ShippingAddress.City,
                    Street = order.ShippingAddress.Street,
                    PostalCode = order.ShippingAddress.PostalCode
                },

                Items = order.Items.Select(item => new OrderItemResponseDto
                {
                    Id = item.Id,
                    ProductId = item.ProductId,
                    ProductName = item.ProductName,
                    UnitPrice = item.UnitPrice,
                    Quantity = item.Quantity,
                    TotalPrice = item.TotalPrice
                }).ToList()
            };

            return ResultHelper.Success(
                "Order found successfully.",
                response);
        }

        public Result Create(CreateOrderRequestDto request)
        {
            if (request.Items == null || request.Items.Count == 0)
                return ResultHelper.Failure("Order must have at least one item.");

            var customer = _customerRepository.GetById(request.CustomerId);

            if (customer == null)
                return ResultHelper.Failure("Customer not found.");

            var address = customer.GetAddress(request.AddressId);

            if (address == null)
                return ResultHelper.Failure("Address not found.");

            try
            {
                var shippingAddress = ShippingAddress.Create(
                    address.City,
                    address.Street,
                    address.PostalCode);

                var order = ShopDDD.Domain.Entities.Order.Create(
                    customer.Id,
                    shippingAddress);

                foreach (var item in request.Items)
                {
                    var product = _productRepository.GetById(item.ProductId);

                    if (product == null)
                        return ResultHelper.Failure("Product not found.");

                    order.AddItem(
                        product.Id,
                        product.Name,
                        product.Price,
                        item.Quantity);
                }

                _orderRepository.Add(order);
                _orderRepository.SaveChanges();

                return ResultHelper.Success(
                    "Order created successfully.",
                    order.Id);
            }
            catch (Exception ex)
            {
                return ResultHelper.FromException(ex);
            }
        }

        public Result AddItem(int orderId, int productId, int quantity)
        {
            var order = _orderRepository.GetById(orderId);

            if (order == null)
                return ResultHelper.Failure("Order not found.");

            var product = _productRepository.GetById(productId);

            if (product == null)
                return ResultHelper.Failure("Product not found.");

            try
            {
                order.AddItem(
                    product.Id,
                    product.Name,
                    product.Price,
                    quantity);

                _orderRepository.SaveChanges();

                return ResultHelper.Success("Item added successfully.");
            }
            catch (Exception ex)
            {
                return ResultHelper.FromException(ex);
            }
        }

        public Result ChangeItemQuantity(int orderId, int itemId, int quantity)
        {
            var order = _orderRepository.GetById(orderId);

            if (order == null)
                return ResultHelper.Failure("Order not found.");

            try
            {
                order.ChangeItemQuantity(itemId, quantity);

                _orderRepository.SaveChanges();

                return ResultHelper.Success("Item quantity updated successfully.");
            }
            catch (Exception ex)
            {
                return ResultHelper.FromException(ex);
            }
        }

        public Result RemoveItem(int orderId, int itemId)
        {
            var order = _orderRepository.GetById(orderId);

            if (order == null)
                return ResultHelper.Failure("Order not found.");

            try
            {
                order.RemoveItem(itemId);

                _orderRepository.SaveChanges();

                return ResultHelper.Success("Item removed successfully.");
            }
            catch (Exception ex)
            {
                return ResultHelper.FromException(ex);
            }
        }

        public Result Pay(int orderId)
        {
            var order = _orderRepository.GetById(orderId);

            if (order == null)
                return ResultHelper.Failure("Order not found.");

            try
            {
                order.Pay();

                _orderRepository.SaveChanges();

                return ResultHelper.Success("Order paid successfully.");
            }
            catch (Exception ex)
            {
                return ResultHelper.FromException(ex);
            }
        }

        public Result Cancel(int orderId)
        {
            var order = _orderRepository.GetById(orderId);

            if (order == null)
                return ResultHelper.Failure("Order not found.");

            try
            {
                order.Cancel();

                _orderRepository.SaveChanges();

                return ResultHelper.Success("Order cancelled successfully.");
            }
            catch (Exception ex)
            {
                return ResultHelper.FromException(ex);
            }
        }

        public Result Delete(int orderId)
        {
            var order = _orderRepository.GetById(orderId);

            if (order == null)
                return ResultHelper.Failure("Order not found.");

            if (order.Status != Domain.Enums.OrderStatus.Cancelled)
                return ResultHelper.Failure("Only cancelled orders can be deleted.");

            try
            {
                _orderRepository.Delete(order);
                _orderRepository.SaveChanges();

                return ResultHelper.Success("Order deleted successfully.");
            }
            catch (Exception ex)
            {
                return ResultHelper.FromException(ex);
            }
        }

    }
}
