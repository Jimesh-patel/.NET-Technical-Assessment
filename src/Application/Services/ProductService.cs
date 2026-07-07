using System;
using System.Threading;
using System.Threading.Tasks;
using Application.Common;
using Application.DTOs.Common;
using Application.DTOs.Products;
using Application.Interfaces;
using AutoMapper;
using Domain.Entities;
using Domain.Exceptions;
using Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace Application.Services;

public class ProductService : IProductService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ILogger<ProductService> _logger;

    public ProductService(
        IUnitOfWork unitOfWork,
        IMapper mapper,
        ILogger<ProductService> logger)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<Result<PagedResult<ProductResponse>>> GetAllAsync(
        PaginationParams paginationParams,
        CancellationToken cancellationToken = default)
    {
        var (items, totalCount) = await _unitOfWork.Products.GetPagedAsync(
            paginationParams.PageNumber,
            paginationParams.PageSize,
            cancellationToken);

        var mapped = _mapper.Map<IEnumerable<ProductResponse>>(items);
        return Result.Success(new PagedResult<ProductResponse>(mapped, totalCount, paginationParams.PageNumber, paginationParams.PageSize));
    }

    public async Task<Result<ProductResponse>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var product = await _unitOfWork.Products.GetByIdAsync(id, cancellationToken);
        if (product == null) return Result.Failure<ProductResponse>(Error.NotFound("Product.NotFound", $"Product {id} not found."));

        return Result.Success(_mapper.Map<ProductResponse>(product));
    }

    public async Task<Result<ProductResponse>> CreateAsync(
        CreateProductRequest request,
        string createdBy,
        CancellationToken cancellationToken = default)
    {
        var product = _mapper.Map<Product>(request);
        product.CreatedBy = createdBy;
        product.CreatedOn = DateTime.UtcNow;

        await _unitOfWork.Products.CreateAsync(product, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Product created with Id: {ProductId}", product.Id);
        return Result.Success(_mapper.Map<ProductResponse>(product));
    }

    public async Task<Result<ProductResponse>> UpdateAsync(
        int id,
        UpdateProductRequest request,
        string modifiedBy,
        CancellationToken cancellationToken = default)
    {
        var product = await _unitOfWork.Products.GetByIdAsync(id, cancellationToken);
        if (product == null) return Result.Failure<ProductResponse>(Error.NotFound("Product.NotFound", $"Product {id} not found."));

        product.ProductName = request.ProductName;
        product.ModifiedBy = modifiedBy;
        product.ModifiedOn = DateTime.UtcNow;

        _unitOfWork.Products.Update(product);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Product updated: {ProductId}", product.Id);
        return Result.Success(_mapper.Map<ProductResponse>(product));
    }

    public async Task<Result> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var product = await _unitOfWork.Products.GetByIdAsync(id, cancellationToken);
        if (product == null) return Result.Failure(Error.NotFound("Product.NotFound", $"Product {id} not found."));

        _unitOfWork.Products.Delete(product);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Product deleted: {ProductId}", id);
        return Result.Success();
    }
}
