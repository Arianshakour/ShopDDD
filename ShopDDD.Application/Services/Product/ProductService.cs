using ShopDDD.Application.Dtos.Product;
using ShopDDD.Application.Interfaces;
using ShopDDD.Domain.Common;
using ShopDDD.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopDDD.Application.Services.Product
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;
        public ProductService(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public Result GetById(int id)
        {
            var product = _productRepository.GetById(id);

            if (product == null)
                return ResultHelper.Failure("Product not found.");

            var response = new ProductResponseDto
            {
                Id = product.Id,
                Name = product.Name,
                Price = product.Price
            };

            return ResultHelper.Success(
                "Product found successfully.",
                response);
        }

        public Result GetAll()
        {
            var products = _productRepository.GetAll();

            var response = products.Select(x => new ProductResponseDto
            {
                Id = x.Id,
                Name = x.Name,
                Price = x.Price
            }).ToList();

            return ResultHelper.Success(
                "Products retrieved successfully.",
                response);
        }


        public Result Create(CreateProductRequestDto request)
        {
            try
            {
                var product = ShopDDD.Domain.Entities.Product.Create(request.Name, request.Price);

                _productRepository.Add(product);
                _productRepository.SaveChanges();

                return ResultHelper.Success("Product created successfully.",
                    product.Id);
            }
            catch (Exception ex)
            {
                return ResultHelper.FromException(ex);
            }
        }

        public Result Update(int id, UpdateProductRequestDto request)
        {
            var product = _productRepository.GetById(id);

            if (product == null)
                return ResultHelper.Failure("Product not found.");

            try
            {
                product.ChangeName(request.Name);
                product.ChangePrice(request.Price);

                _productRepository.SaveChanges();

                return ResultHelper.Success("Product updated successfully.");
            }
            catch (Exception ex)
            {
                return ResultHelper.FromException(ex);
            }
        }

        public Result Delete(int id)
        {
            var product = _productRepository.GetById(id);

            if (product == null)
                return ResultHelper.Failure("Product not found.");

            try
            {
                _productRepository.Delete(product);
                _productRepository.SaveChanges();

                return ResultHelper.Success("Product deleted successfully.");
            }
            catch (Exception ex)
            {
                return ResultHelper.FromException(ex);
            }
        }
    }
}
