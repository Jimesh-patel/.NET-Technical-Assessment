using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Domain.Entities;

namespace Domain.Interfaces;

public interface IItemRepository
{
    Task<IEnumerable<Item>> GetByProductIdAsync(int productId, CancellationToken cancellationToken = default);
    Task<Item?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task CreateAsync(Item item, CancellationToken cancellationToken = default);
    void Update(Item item);
    void Delete(Item item);
}
