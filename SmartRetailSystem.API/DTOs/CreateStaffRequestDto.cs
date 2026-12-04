
using System.ComponentModel.DataAnnotations;

namespace SmartRetailSystem.API.DTOs
{
    public class CreateStaffRequestDto
    {
        [Required]
        [MaxLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [MaxLength(256)]
        public string Email { get; set; } = string.Empty;

        [Required]
        [MinLength(8)]
        public string Password { get; set; } = string.Empty;

        [Required]
        [MaxLength(20)]
        public string EmployeeCode { get; set; } = string.Empty;

        [Phone]
        [MaxLength(20)]
        public string? Phone { get; set; }

        [Required]
        [MaxLength(100)]
        public string Department { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string Designation { get; set; } = string.Empty;

        [MaxLength(20)]
        public string? Gender { get; set; }

        public DateTime? DateOfBirth { get; set; }

        [Required]
        public DateTime JoiningDate { get; set; }

        [MaxLength(500)]
        public string? Address { get; set; }

        [Range(0, 9999999999)]
        public decimal Salary { get; set; }

        [Required]
        public string EmploymentStatus { get; set; } = "Active";
    }
}
