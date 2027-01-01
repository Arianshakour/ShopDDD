using ShopDDD.Application.Dtos.Customer;
using ShopDDD.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopDDD.Application.Services.Customer
{
    public interface ICustomerService
    {
        Result Create(CreateCustomerRequestDto request);
        Result GetById(int id);
        Result GetAll();
        Result Update(int id, UpdateCustomerRequestDto request);
        Result Delete(int id);
        Result AddAddress(int customerId, AddAddressRequestDto request);
        Result UpdateAddress(int customerId, int addressId, UpdateAddressRequestDto request);
        Result RemoveAddress(int customerId, int addressId);
    }
}
