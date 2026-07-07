using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Application.DTOs.Common;
using Application.DTOs.Items;
using Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers.v1;

/// <summary>
/// Items Controller - CRUD for items nested under products
/// </summary>
[ApiController]
[Route("api/v1/products/{productId:int}/items")]
[Authorize]
public class ItemsController : BaseApiController
{
    private readonly IItemService _itemService;

    public ItemsController(IItemService itemService)
    {
        _itemService = itemService;
    }

    /// <summary>
    /// Get all items for a product
    /// </summary>
    [HttpGet]
    [Authorize(Roles = "User,Admin")]
    public async Task<IActionResult> GetByProduct(int productId, CancellationToken cancellationToken)
    {
        var result = await _itemService.GetByProductIdAsync(productId, cancellationToken);
        return HandleResult(result);
    }

    /// <summary>
    /// Create a new item for a product
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create(
        int productId,
        [FromBody] CreateItemRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _itemService.CreateAsync(productId, request, cancellationToken);
        return result.IsSuccess 
            ? StatusCode(201, ApiResponse<ItemResponse>.SuccessResult(result.Value, "Item created successfully."))
            : HandleFailure(result.Error);
    }

    /// <summary>
    /// Update an item
    /// </summary>
    [HttpPut("{itemId:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(
        int productId,
        int itemId,
        [FromBody] UpdateItemRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _itemService.UpdateAsync(productId, itemId, request, cancellationToken);
        return result.IsSuccess 
            ? Ok(ApiResponse<ItemResponse>.SuccessResult(result.Value, "Item updated successfully."))
            : HandleFailure(result.Error);
    }

    /// <summary>
    /// Delete an item
    /// </summary>
    [HttpDelete("{itemId:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(
        int productId,
        int itemId,
        CancellationToken cancellationToken)
    {
        var result = await _itemService.DeleteAsync(productId, itemId, cancellationToken);
        return result.IsSuccess 
            ? Ok(ApiResponse.SuccessResult("Item deleted successfully."))
            : HandleFailure(result.Error);
    }
}
