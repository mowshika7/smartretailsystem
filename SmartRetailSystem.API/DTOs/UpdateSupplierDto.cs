namespace SmartRetailSystem.API.DTOs
{
    public class UpdateSupplierDto
    {
        public string SupplierName { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? Address { get; set; }
    }
}