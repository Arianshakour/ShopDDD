using ShopDDD.Application.Dtos.Product;
using ShopDDD.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopDDD.Application.Services.Product
{
    public interface IProductService
    {
        Result GetById(int id);
        Result GetAll();
        Result Create(CreateProductRequestDto request);
        Result Update(int id, UpdateProductRequestDto request);
        Result Delete(int id);
    }
}
