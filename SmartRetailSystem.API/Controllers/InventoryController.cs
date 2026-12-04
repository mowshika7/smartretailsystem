using Microsoft.AspNetCore.Mvc;
using SmartRetailSystem.API.DTOs;
using SmartRetailSystem.API.Services;

namespace SmartRetailSystem.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class InventoryController : ControllerBase
    {
        private readonly IInventoryService _inventoryService;

        public InventoryController(IInventoryService inventoryService)
        {
            _inventoryService = inventoryService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllInventory()
        {
            var inventory = await _inventoryService.GetAllInventoryAsync();
            return Ok(inventory);
        }

        [HttpGet("{productId}")]
        public async Task<IActionResult> GetInventoryByProductId(int productId)
        {
            var inventory = await _inventoryService
                .GetInventoryByProductIdAsync(productId);

            if (inventory == null)
                return NotFound("Inventory not found");

            return Ok(inventory);
        }

        [HttpPut("{productId}")]
        public async Task<IActionResult> UpdateInventory(
            int productId, UpdateInventoryDto dto)
        {
            var updated = await _inventoryService
                .UpdateInventoryAsync(productId, dto.Quantity);

            if (!updated)
                return NotFound("Inventory not found");

            var inventory = await _inventoryService
                .GetInventoryByProductIdAsync(productId);

            return Ok(inventory);
        }

        [HttpGet("low-stock")]
        public async Task<IActionResult> GetLowStockItems()
        {
            var lowStockItems = await _inventoryService.GetLowStockItemsAsync();
            return Ok(lowStockItems);
        }
        [HttpGet("activity")]
        public async Task<IActionResult> GetStockActivity()
        {
            var activities = await _inventoryService.GetStockActivityAsync();
            return Ok(activities);
        }
    }
}