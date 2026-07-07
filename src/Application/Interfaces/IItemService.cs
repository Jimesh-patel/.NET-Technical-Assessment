using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Application.DTOs.Items;
using Application.Common;

namespace Application.Interfaces;

public interface IItemService
{
    Task<Result<IEnumerable<ItemResponse>>> GetByProductIdAsync(int productId, CancellationToken cancellationToken = default);
    Task<Result<ItemResponse>> CreateAsync(int productId, CreateItemRequest request, CancellationToken cancellationToken = default);
    Task<Result<ItemResponse>> UpdateAsync(int productId, int itemId, UpdateItemRequest request, CancellationToken cancellationToken = default);
    Task<Result> DeleteAsync(int productId, int itemId, CancellationToken cancellationToken = default);
}
