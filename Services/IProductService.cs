using DotNetCrudApi.DTOs;
using System.Threading;
using System.Threading.Tasks;

namespace DotNetCrudApi.Services
{
    public interface IProductService
    {
        Task<PagedResponseDto<ProductDto>> GetPagedAsync(PaginationParametersDto parameters, CancellationToken cancellationToken);
        Task<ProductDto?> GetByIdAsync(int id, CancellationToken cancellationToken);
        Task<ProductDto> CreateAsync(CreateProductDto createDto, CancellationToken cancellationToken);
        Task<bool> UpdateAsync(int id, UpdateProductDto updateDto, CancellationToken cancellationToken);
        Task<ProductDto?> PatchAsync(int id, PatchProductDto patchDto, CancellationToken cancellationToken);
        Task<bool> DeleteAsync(int id, CancellationToken cancellationToken);
    }
}
