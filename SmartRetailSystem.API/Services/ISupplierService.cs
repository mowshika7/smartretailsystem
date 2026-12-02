
using SmartRetail.API.Models;

namespace SmartRetailSystem.API.Services
{
    public interface ISupplierService
    {
        Task<List<Supplier>> GetAllSuppliersAsync();

        Task<Supplier?> GetSupplierByIdAsync(int id);

        Task<Supplier> CreateSupplierAsync(Supplier supplier);

        Task<bool> UpdateSupplierAsync(int id, Supplier supplier);

        Task<bool> DeleteSupplierAsync(int id);
    }
}
