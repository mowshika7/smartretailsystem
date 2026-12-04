using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartRetailSystem.API.Models
{
    [Table("StaffProfiles")]
    public class StaffProfile
    {
        [Key]
        public int StaffId { get; set; }

        public int UserId { get; set; }

        public string EmployeeCode { get; set; } = string.Empty;

        public string? Phone { get; set; }

        public string Department { get; set; } = string.Empty;

        public string Designation { get; set; } = string.Empty;

        public string? Gender { get; set; }

        public DateTime? DateOfBirth { get; set; }

        public DateTime JoiningDate { get; set; }

        public string? Address { get; set; }

        public decimal Salary { get; set; }

        public string EmploymentStatus { get; set; } = "Active";

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }
    }
}