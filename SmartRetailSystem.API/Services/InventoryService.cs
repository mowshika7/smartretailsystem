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

            inventory.Quantity = quantity;
            inventory.LastUpdated = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<Inventory>> GetLowStockItemsAsync()
        {
            return await _context.Inventories
                .Where(i => i.Quantity <= i.ReorderLevel)
                .ToListAsync();
        }
    }
}