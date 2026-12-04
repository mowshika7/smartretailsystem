using SmartRetail.API.Models;

namespace SmartRetailSystem.API.Services
{
    public interface IInventoryService
    {
        Task<List<Inventory>> GetAllInventoryAsync();
        Task<Inventory?> GetInventoryByProductIdAsync(int productId);
        Task<bool> UpdateInventoryAsync(int productId, int quantity);
        Task<List<Inventory>> GetLowStockItemsAsync();

        Task<List<StockActivity>> GetStockActivityAsync();
    }
}