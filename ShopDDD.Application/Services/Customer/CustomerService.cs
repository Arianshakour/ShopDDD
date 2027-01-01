using ShopDDD.Application.Dtos.Customer;
using ShopDDD.Application.Interfaces;
using ShopDDD.Domain.Common;
using ShopDDD.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopDDD.Application.Services.Customer
{
    public class CustomerService : ICustomerService
    {
        private readonly ICustomerRepository _customerRepository;
        public CustomerService(ICustomerRepository customerRepository)
        {
            _customerRepository = customerRepository;
        }

        public Result GetById(int id)
        {
            var customer = _customerRepository.GetById(id);

            if (customer == null)
                return ResultHelper.Failure("Customer not found.");

            var response = new CustomerResponseDto
            {
                Id = customer.Id,
                FirstName = customer.FirstName,
                LastName = customer.LastName,
                Email = customer.Email,

                Addresses = customer.Addresses.Select(x => new AddressResponseDto
                {
                    Id = x.Id,
                    City = x.City,
                    Street = x.Street,
                    PostalCode = x.PostalCode
                }).ToList()
            };

            return ResultHelper.Success(
                "Customer found successfully.",
                response);
        }

        public Result GetAll()
        {
            var customers = _customerRepository.GetAll();

            var response = customers.Select(customer => new CustomerResponseDto
            {
                Id = customer.Id,
                FirstName = customer.FirstName,
                LastName = customer.LastName,
                Email = customer.Email,

                Addresses = customer.Addresses.Select(x => new AddressResponseDto
                {
                    Id = x.Id,
                    City = x.City,
                    Street = x.Street,
                    PostalCode = x.PostalCode
                }).ToList()
            }).ToList();

            return ResultHelper.Success(
                "Customers retrieved successfully.",
                response);
        }

        public Result Create(CreateCustomerRequestDto request)
        {
            try
            {
                var customer = ShopDDD.Domain.Entities.Customer.Create(
                    request.FirstName,
                    request.LastName,
                    request.Email);

                _customerRepository.Add(customer);
                _customerRepository.SaveChanges();

                return ResultHelper.Success(
                    "Customer created successfully.",
                    customer.Id);
            }
            catch (Exception ex)
            {
                return ResultHelper.FromException(ex);
            }
        }

        public Result Update(int id, UpdateCustomerRequestDto request)
        {
            var customer = _customerRepository.GetById(id);

            if (customer == null)
                return ResultHelper.Failure("Customer not found.");

            try
            {
                customer.ChangeName(request.FirstName, request.LastName);
                customer.ChangeEmail(request.Email);

                _customerRepository.SaveChanges();

                return ResultHelper.Success("Customer updated successfully.");
            }
            catch (Exception ex)
            {
                return ResultHelper.FromException(ex);
            }
        }

        public Result Delete(int id)
        {
            var customer = _customerRepository.GetById(id);

            if (customer == null)
                return ResultHelper.Failure("Customer not found.");

            try
            {
                _customerRepository.Delete(customer);
                _customerRepository.SaveChanges();

                return ResultHelper.Success("Customer deleted successfully.");
            }
            catch (Exception ex)
            {
                return ResultHelper.FromException(ex);
            }
        }

        public Result AddAddress(int customerId, AddAddressRequestDto request)
        {
            var customer = _customerRepository.GetById(customerId);

            if (customer == null)
                return ResultHelper.Failure("Customer not found.");

            try
            {
                var address = Address.Create(
                    request.City,
                    request.Street,
                    request.PostalCode);

                customer.AddAddress(address);

                _customerRepository.SaveChanges();

                return ResultHelper.Success(
                    "Address added successfully.",
                    address.Id);
            }
            catch (Exception ex)
            {
                return ResultHelper.FromException(ex);
            }
        }

        public Result UpdateAddress(int customerId,int addressId,UpdateAddressRequestDto request)
        {
            var customer = _customerRepository.GetById(customerId);

            if (customer == null)
                return ResultHelper.Failure("Customer not found.");

            try
            {
                customer.ChangeAddress(
                    addressId,
                    request.City,
                    request.Street,
                    request.PostalCode);

                _customerRepository.SaveChanges();

                return ResultHelper.Success(
                    "Address updated successfully.");
            }
            catch (Exception ex)
            {
                return ResultHelper.FromException(ex);
            }
        }

        public Result RemoveAddress(int customerId, int addressId)
        {
            var customer = _customerRepository.GetById(customerId);

            if (customer == null)
                return ResultHelper.Failure("Customer not found.");

            try
            {
                customer.RemoveAddress(addressId);

                _customerRepository.SaveChanges();

                return ResultHelper.Success("Address removed successfully.");
            }
            catch (Exception ex)
            {
                return ResultHelper.FromException(ex);
            }
        }
    }
}
