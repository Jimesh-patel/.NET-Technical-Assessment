using Domain.Entities;
using Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Data.Seeding;

public class DataSeeder
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<DataSeeder> _logger;

    public DataSeeder(ApplicationDbContext context, ILogger<DataSeeder> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task SeedAsync()
    {
        try
        {
            await _context.Database.MigrateAsync();

            await SeedUsersAsync();
            await SeedProductsAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while seeding the database.");
            throw;
        }
    }

    private async Task SeedUsersAsync()
    {
        if (await _context.Users.AnyAsync())
        {
            _logger.LogInformation("Users already seeded.");
            return;
        }

        var adminUser = new User
        {
            Username = "admin",
            Email = "admin@gmail.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
            Role = UserRole.Admin,
            CreatedOn = DateTime.UtcNow
        };

        await _context.Users.AddAsync(adminUser);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Admin user seeded: admin@crn.com");
    }

    private async Task SeedProductsAsync()
    {
        if (await _context.Products.AnyAsync())
        {
            _logger.LogInformation("Products already seeded.");
            return;
        }

        var products = new[]
        {
            new Product { ProductName = "Laptop Pro", CreatedBy = "admin", CreatedOn = DateTime.UtcNow },
            new Product { ProductName = "Wireless Mouse", CreatedBy = "admin", CreatedOn = DateTime.UtcNow },
            new Product { ProductName = "Mechanical Keyboard", CreatedBy = "admin", CreatedOn = DateTime.UtcNow },
            new Product { ProductName = "4K Monitor", CreatedBy = "admin", CreatedOn = DateTime.UtcNow },
            new Product { ProductName = "USB-C Hub", CreatedBy = "admin", CreatedOn = DateTime.UtcNow },
            new Product { ProductName = "Webcam HD", CreatedBy = "admin", CreatedOn = DateTime.UtcNow },
            new Product { ProductName = "Noise Cancelling Headphones", CreatedBy = "admin", CreatedOn = DateTime.UtcNow },
            new Product { ProductName = "Laptop Stand", CreatedBy = "admin", CreatedOn = DateTime.UtcNow },
            new Product { ProductName = "External SSD 1TB", CreatedBy = "admin", CreatedOn = DateTime.UtcNow },
            new Product { ProductName = "Portable Charger", CreatedBy = "admin", CreatedOn = DateTime.UtcNow },
        };

        await _context.Products.AddRangeAsync(products);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Seeded {Count} products.", products.Length);

        // Seed 20 items across the products
        var savedProducts = await _context.Products.ToListAsync();
        var items = new[]
        {
            new Item { ProductId = savedProducts[0].Id, Quantity = 15 },
            new Item { ProductId = savedProducts[0].Id, Quantity = 5 },
            new Item { ProductId = savedProducts[1].Id, Quantity = 50 },
            new Item { ProductId = savedProducts[1].Id, Quantity = 20 },
            new Item { ProductId = savedProducts[2].Id, Quantity = 30 },
            new Item { ProductId = savedProducts[2].Id, Quantity = 10 },
            new Item { ProductId = savedProducts[3].Id, Quantity = 8 },
            new Item { ProductId = savedProducts[3].Id, Quantity = 3 },
            new Item { ProductId = savedProducts[4].Id, Quantity = 45 },
            new Item { ProductId = savedProducts[4].Id, Quantity = 25 },
            new Item { ProductId = savedProducts[5].Id, Quantity = 12 },
            new Item { ProductId = savedProducts[5].Id, Quantity = 7 },
            new Item { ProductId = savedProducts[6].Id, Quantity = 18 },
            new Item { ProductId = savedProducts[6].Id, Quantity = 9 },
            new Item { ProductId = savedProducts[7].Id, Quantity = 22 },
            new Item { ProductId = savedProducts[7].Id, Quantity = 11 },
            new Item { ProductId = savedProducts[8].Id, Quantity = 40 },
            new Item { ProductId = savedProducts[8].Id, Quantity = 16 },
            new Item { ProductId = savedProducts[9].Id, Quantity = 35 },
            new Item { ProductId = savedProducts[9].Id, Quantity = 14 },
        };

        await _context.Items.AddRangeAsync(items);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Seeded {Count} items.", items.Length);
    }
}
