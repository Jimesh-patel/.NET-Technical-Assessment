using Application.Common;
using Application.DTOs.Common;
using Application.DTOs.Products;
using Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace API.Controllers.v1;

/// <summary>
/// Products Controller - Full CRUD with pagination
/// </summary>
[ApiController]
[Route("api/v1/products")]
[Authorize]
public class ProductsController : BaseApiController
{
    private readonly IProductService _productService;

    public ProductsController(IProductService productService)
    {
        _productService = productService;
    }

    /// <summary>
    /// Get all products with pagination
    /// </summary>
    [HttpGet]
    [Authorize(Roles = "User,Admin")]
    public async Task<IActionResult> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        var paginationParams = new PaginationParams { PageNumber = page, PageSize = pageSize };
        var result = await _productService.GetAllAsync(paginationParams, cancellationToken);
        return HandleResult(result);
    }

    /// <summary>
    /// Get product by ID
    /// </summary>
    [HttpGet("{id:int}")]
    [Authorize(Roles = "User,Admin")]
    public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
    {
        var result = await _productService.GetByIdAsync(id, cancellationToken);
        return HandleResult(result);
    }

    /// <summary>
    /// Create a new product
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create(
        [FromBody] CreateProductRequest request,
        CancellationToken cancellationToken)
    {
        var createdBy = User.FindFirstValue(ClaimTypes.Name) ?? "unknown";
        var result = await _productService.CreateAsync(request, createdBy, cancellationToken);
        return result.IsSuccess
            ? CreatedAtAction(nameof(GetById), new { id = result.Value.Id },
                ApiResponse<ProductResponse>.SuccessResult(result.Value, "Product created successfully."))
            : HandleFailure(result.Error);
    }

    /// <summary>
    /// Update an existing product
    /// </summary>
    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(
        int id,
        [FromBody] UpdateProductRequest request,
        CancellationToken cancellationToken)
    {
        var modifiedBy = User.FindFirstValue(ClaimTypes.Name) ?? "unknown";
        var result = await _productService.UpdateAsync(id, request, modifiedBy, cancellationToken);
        return result.IsSuccess
            ? Ok(ApiResponse<ProductResponse>.SuccessResult(result.Value, "Product updated successfully."))
            : HandleFailure(result.Error);
    }

    /// <summary>
    /// Delete a product
    /// </summary>
    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var result = await _productService.DeleteAsync(id, cancellationToken);
        return result.IsSuccess
            ? Ok(ApiResponse.SuccessResult("Product deleted successfully."))
            : HandleFailure(result.Error);
    }
}
