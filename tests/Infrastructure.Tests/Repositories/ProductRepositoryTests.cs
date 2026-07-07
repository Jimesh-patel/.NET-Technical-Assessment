using System;
using System.Linq;
using System.Threading.Tasks;
using Domain.Entities;
using FluentAssertions;
using Infrastructure.Data;
using Infrastructure.Data.Repositories;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Infrastructure.Tests.Repositories;

public class ProductRepositoryTests : IDisposable
{
    private readonly ApplicationDbContext _context;
    private readonly ProductRepository _repository;

    public ProductRepositoryTests()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new ApplicationDbContext(options);
        _repository = new ProductRepository(_context);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsAllProducts()
    {
        // Arrange
        _context.Products.AddRange(
            new Product { ProductName = "Product 1", CreatedOn = DateTime.UtcNow },
            new Product { ProductName = "Product 2", CreatedOn = DateTime.UtcNow }
        );
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.GetAllAsync();

        // Assert
        result.Should().HaveCount(2);
    }

    [Fact]
    public async Task GetByIdAsync_WhenExists_ReturnsProduct()
    {
        // Arrange
        var product = new Product { ProductName = "Test Product", CreatedOn = DateTime.UtcNow };
        _context.Products.Add(product);
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.GetByIdAsync(product.Id);

        // Assert
        result.Should().NotBeNull();
        result!.ProductName.Should().Be("Test Product");
    }

    [Fact]
    public async Task GetByIdAsync_WhenNotExists_ReturnsNull()
    {
        // Act
        var result = await _repository.GetByIdAsync(999);

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task CreateAsync_AddsProductToDatabase()
    {
        // Arrange
        var product = new Product { ProductName = "New Product", CreatedOn = DateTime.UtcNow };

        // Act
        await _repository.CreateAsync(product);
        await _context.SaveChangesAsync();

        // Assert
        var saved = await _context.Products.FirstOrDefaultAsync(p => p.ProductName == "New Product");
        saved.Should().NotBeNull();
    }

    [Fact]
    public async Task Delete_RemovesProductFromDatabase()
    {
        // Arrange
        var product = new Product { ProductName = "To Delete", CreatedOn = DateTime.UtcNow };
        _context.Products.Add(product);
        await _context.SaveChangesAsync();

        // Reload without AsNoTracking for delete
        var toDelete = await _context.Products.FirstAsync(p => p.Id == product.Id);

        // Act
        _repository.Delete(toDelete);
        await _context.SaveChangesAsync();

        // Assert
        var result = await _context.Products.FindAsync(product.Id);
        result.Should().BeNull();
    }

    [Fact]
    public async Task GetPagedAsync_ReturnsPaginatedResults()
    {
        // Arrange
        for (var i = 1; i <= 15; i++)
        {
            _context.Products.Add(new Product { ProductName = $"Product {i}", CreatedOn = DateTime.UtcNow });
        }
        await _context.SaveChangesAsync();

        // Act
        var (items, totalCount) = await _repository.GetPagedAsync(1, 10);

        // Assert
        items.Should().HaveCount(10);
        totalCount.Should().Be(15);
    }

    public void Dispose()
    {
        _context.Dispose();
        GC.SuppressFinalize(this);
    }
}
