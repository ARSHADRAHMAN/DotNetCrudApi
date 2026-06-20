using DotNetCrudApi.Data;
using DotNetCrudApi.DTOs;
using DotNetCrudApi.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace DotNetCrudApi.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _repository;

        public ProductService(IProductRepository repository)
        {
            _repository = repository;
        }

        public async Task<PagedResponseDto<ProductDto>> GetPagedAsync(PaginationParametersDto parameters, CancellationToken cancellationToken)
        {
            var (products, totalCount) = await _repository.GetPagedAsync(parameters.PageNumber, parameters.PageSize, cancellationToken);
            
            var productDtos = products.Select(p => MapToDto(p));
            
            return new PagedResponseDto<ProductDto>(productDtos, totalCount, parameters.PageNumber, parameters.PageSize);
        }

        public async Task<ProductDto?> GetByIdAsync(int id, CancellationToken cancellationToken)
        {
            var product = await _repository.GetByIdAsync(id, cancellationToken);
            return product == null ? null : MapToDto(product);
        }

        public async Task<ProductDto> CreateAsync(CreateProductDto createDto, CancellationToken cancellationToken)
        {
            var product = new Product
            {
                Name = createDto.Name,
                Description = createDto.Description,
                Price = createDto.Price,
                Stock = createDto.Stock,
                CreatedAt = DateTime.UtcNow
            };

            var createdProduct = await _repository.AddAsync(product, cancellationToken);
            return MapToDto(createdProduct);
        }

        public async Task<bool> UpdateAsync(int id, UpdateProductDto updateDto, CancellationToken cancellationToken)
        {
            var existingProduct = await _repository.GetByIdAsync(id, cancellationToken);
            if (existingProduct == null)
            {
                return false;
            }

            existingProduct.Name = updateDto.Name;
            existingProduct.Description = updateDto.Description;
            existingProduct.Price = updateDto.Price;
            existingProduct.Stock = updateDto.Stock;

            await _repository.UpdateAsync(existingProduct, cancellationToken);
            return true;
        }

        public async Task<ProductDto?> PatchAsync(int id, PatchProductDto patchDto, CancellationToken cancellationToken)
        {
            var existingProduct = await _repository.GetByIdAsync(id, cancellationToken);
            if (existingProduct == null)
            {
                return null;
            }

            // Apply patch partially based on provided values
            if (patchDto.Name != null)
            {
                existingProduct.Name = patchDto.Name;
            }
            if (patchDto.Description != null)
            {
                existingProduct.Description = patchDto.Description;
            }
            if (patchDto.Price.HasValue)
            {
                existingProduct.Price = patchDto.Price.Value;
            }
            if (patchDto.Stock.HasValue)
            {
                existingProduct.Stock = patchDto.Stock.Value;
            }

            await _repository.UpdateAsync(existingProduct, cancellationToken);
            return MapToDto(existingProduct);
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken)
        {
            var existingProduct = await _repository.GetByIdAsync(id, cancellationToken);
            if (existingProduct == null)
            {
                return false;
            }

            await _repository.DeleteAsync(id, cancellationToken);
            return true;
        }

        private static ProductDto MapToDto(Product product)
        {
            return new ProductDto
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                Stock = product.Stock,
                CreatedAt = product.CreatedAt
            };
        }
    }
}
