using MiniErp.Application.Abstractions;
using MiniErp.Application.DTOs;
using MiniErp.Domain.Entities;

namespace MiniErp.Application.Services;

public class InventoryService
{
    private readonly IRepository<InventoryItem> _inventoryRepository;

    public InventoryService(IRepository<InventoryItem> inventoryRepository)
    {
        _inventoryRepository = inventoryRepository;
    }

    public Task<IReadOnlyList<InventoryItem>> GetAllAsync(CancellationToken cancellationToken = default) =>
        _inventoryRepository.GetAllAsync(cancellationToken);

    public Task<InventoryItem?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        _inventoryRepository.GetByIdAsync(id, cancellationToken);

    public async Task<InventoryItem> CreateAsync(InventoryItemRequest request, CancellationToken cancellationToken = default)
    {
        var item = new InventoryItem
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            SKU = request.SKU,
            Quantity = request.Quantity,
            UnitPrice = request.UnitPrice,
            Description = request.Description
        };

        await _inventoryRepository.AddAsync(item, cancellationToken);
        return item;
    }

    public async Task<bool> UpdateAsync(Guid id, InventoryItemRequest request, CancellationToken cancellationToken = default)
    {
        var item = await _inventoryRepository.GetByIdAsync(id, cancellationToken);
        if (item is null)
        {
            return false;
        }

        item.Name = request.Name;
        item.SKU = request.SKU;
        item.Quantity = request.Quantity;
        item.UnitPrice = request.UnitPrice;
        item.Description = request.Description;

        await _inventoryRepository.UpdateAsync(item, cancellationToken);
        return true;
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var item = await _inventoryRepository.GetByIdAsync(id, cancellationToken);
        if (item is null)
        {
            return false;
        }

        await _inventoryRepository.DeleteAsync(item, cancellationToken);
        return true;
    }
}
