using Microsoft.EntityFrameworkCore;
using SmartRetail.API.Models;
using SmartRetailSystem.API.Data;

namespace SmartRetailSystem.API.Services
{
    public class InventoryService : IInventoryService
    {
        private readonly ApplicationDbContext _context;

        public InventoryService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Inventory>> GetAllInventoryAsync()
        {
            return await _context.Inventories.ToListAsync();
        }

        public async Task<Inventory?> GetInventoryByProductIdAsync(int productId)
        {
            return await _context.Inventories
                .FirstOrDefaultAsync(i => i.ProductId == productId);
        }


        public async Task<bool> UpdateInventoryAsync(int productId, int quantity)
        {
            var inventory = await _context.Inventories
                .FirstOrDefaultAsync(i => i.ProductId == productId);

            if (inventory == null)
                return false;

            int previousQuantity = inventory.Quantity;

            inventory.Quantity = quantity;
            inventory.LastUpdated = DateTime.UtcNow;

            var activity = new StockActivity
            {
                ProductId = productId,
                PreviousQuantity = previousQuantity,
                UpdatedQuantity = quantity,
                UpdatedAt = DateTime.UtcNow
            };

            _context.StockActivities.Add(activity);

            await _context.SaveChangesAsync();

            return true;
        }


        public async Task<List<Inventory>> GetLowStockItemsAsync()
        {
            return await _context.Inventories
                .Where(i => i.Quantity <= i.ReorderLevel)
                .ToListAsync();
        }
        public async Task<List<StockActivity>> GetStockActivityAsync()
        {
            return await _context.StockActivities
                .OrderByDescending(a => a.UpdatedAt)
                .ToListAsync();
        }
    }
}