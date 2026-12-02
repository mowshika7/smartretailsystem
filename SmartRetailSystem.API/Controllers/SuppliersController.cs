
using Microsoft.AspNetCore.Mvc;
using SmartRetail.API.Models;
using SmartRetailSystem.API.DTOs;
using SmartRetailSystem.API.Services;

namespace SmartRetailSystem.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SuppliersController : ControllerBase
    {
        private readonly ISupplierService _supplierService;

        public SuppliersController(ISupplierService supplierService)
        {
            _supplierService = supplierService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllSuppliers()
        {
            var suppliers = await _supplierService.GetAllSuppliersAsync();

            return Ok(suppliers);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetSupplierById(int id)
        {
            var supplier = await _supplierService.GetSupplierByIdAsync(id);

            if (supplier == null)
                return NotFound("Supplier not found");

            return Ok(supplier);
        }

        [HttpPost]
        public async Task<IActionResult> CreateSupplier(CreateSupplierDto dto)
        {
            var supplier = new Supplier
            {
                SupplierName = dto.SupplierName,
                Phone = dto.Phone,
                Email = dto.Email,
                Address = dto.Address
            };

            var result = await _supplierService.CreateSupplierAsync(supplier);

            return Ok(result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateSupplier(
            int id, UpdateSupplierDto dto)
        {
            var supplier = new Supplier
            {
                SupplierName = dto.SupplierName,
                Phone = dto.Phone,
                Email = dto.Email,
                Address = dto.Address
            };

            var updated = await _supplierService.UpdateSupplierAsync(id, supplier);

            if (!updated)
                return NotFound("Supplier not found");

            var result = await _supplierService.GetSupplierByIdAsync(id);

            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSupplier(int id)
        {
            var deleted = await _supplierService.DeleteSupplierAsync(id);

            if (!deleted)
                return NotFound("Supplier not found");

            return Ok("Supplier deleted successfully");
        }
    }
}
