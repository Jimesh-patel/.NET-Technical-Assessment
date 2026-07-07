using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Application.Common;
using Application.DTOs.Items;
using Application.Interfaces;
using AutoMapper;
using Domain.Entities;
using Domain.Exceptions;
using Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace Application.Services;

public class ItemService : IItemService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ILogger<ItemService> _logger;

    public ItemService(
        IUnitOfWork unitOfWork,
        IMapper mapper,
        ILogger<ItemService> logger)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<Result<IEnumerable<ItemResponse>>> GetByProductIdAsync(
        int productId,
        CancellationToken cancellationToken = default)
    {
        // Validate product exists
        var product = await _unitOfWork.Products.GetByIdAsync(productId, cancellationToken);
        if (product == null) return Result.Failure<IEnumerable<ItemResponse>>(Error.NotFound("Product.NotFound", $"Product {productId} not found."));

        var items = await _unitOfWork.Items.GetByProductIdAsync(productId, cancellationToken);
        return Result.Success(_mapper.Map<IEnumerable<ItemResponse>>(items));
    }

    public async Task<Result<ItemResponse>> CreateAsync(
        int productId,
        CreateItemRequest request,
        CancellationToken cancellationToken = default)
    {
        // Validate product exists
        var product = await _unitOfWork.Products.GetByIdAsync(productId, cancellationToken);
        if (product == null) return Result.Failure<ItemResponse>(Error.NotFound("Product.NotFound", $"Product {productId} not found."));

        var item = _mapper.Map<Item>(request);
        item.ProductId = productId;

        await _unitOfWork.Items.CreateAsync(item, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Item created with Id: {ItemId} for Product: {ProductId}", item.Id, productId);
        return Result.Success(_mapper.Map<ItemResponse>(item));
    }

    public async Task<Result<ItemResponse>> UpdateAsync(
        int productId,
        int itemId,
        UpdateItemRequest request,
        CancellationToken cancellationToken = default)
    {
        // Validate product exists
        var product = await _unitOfWork.Products.GetByIdAsync(productId, cancellationToken);
        if (product == null) return Result.Failure<ItemResponse>(Error.NotFound("Product.NotFound", $"Product {productId} not found."));

        var item = await _unitOfWork.Items.GetByIdAsync(itemId, cancellationToken);
        if (item == null || item.ProductId != productId)
        {
            return Result.Failure<ItemResponse>(Error.NotFound("Item.NotFound", $"Item {itemId} not found in product {productId}."));
        }

        item.Quantity = request.Quantity;
        _unitOfWork.Items.Update(item);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Item updated: {ItemId}", itemId);
        return Result.Success(_mapper.Map<ItemResponse>(item));
    }

    public async Task<Result> DeleteAsync(
        int productId,
        int itemId,
        CancellationToken cancellationToken = default)
    {
        // Validate product exists
        var product = await _unitOfWork.Products.GetByIdAsync(productId, cancellationToken);
        if (product == null) return Result.Failure(Error.NotFound("Product.NotFound", $"Product {productId} not found."));

        var item = await _unitOfWork.Items.GetByIdAsync(itemId, cancellationToken);
        if (item == null || item.ProductId != productId)
        {
            return Result.Failure(Error.NotFound("Item.NotFound", $"Item {itemId} not found in product {productId}."));
        }

        _unitOfWork.Items.Delete(item);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Item deleted: {ItemId} from Product: {ProductId}", itemId, productId);
        return Result.Success();
    }
}
