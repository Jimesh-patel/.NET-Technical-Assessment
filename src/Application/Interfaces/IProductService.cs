using System.Threading;
using System.Threading.Tasks;
using Application.Common;
using Application.DTOs.Common;
using Application.DTOs.Products;

namespace Application.Interfaces;

public interface IProductService
{
    Task<Result<PagedResult<ProductResponse>>> GetAllAsync(PaginationParams paginationParams, CancellationToken cancellationToken = default);
    Task<Result<ProductResponse>> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Result<ProductResponse>> CreateAsync(CreateProductRequest request, string createdBy, CancellationToken cancellationToken = default);
    Task<Result<ProductResponse>> UpdateAsync(int id, UpdateProductRequest request, string modifiedBy, CancellationToken cancellationToken = default);
    Task<Result> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
