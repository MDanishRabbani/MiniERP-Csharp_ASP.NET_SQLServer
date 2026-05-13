namespace MiniErp.Application.DTOs;

public record InventoryItemRequest(string Name, string SKU, int Quantity, decimal UnitPrice, string? Description);
