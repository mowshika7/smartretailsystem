
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartRetailSystem.API.Models
{
    [Table("Roles")]
    public class Role
    {
        [Key]
        public int RoleId { get; set; }

        [Required]
        [MaxLength(30)]
        public string RoleName { get; set; } = string.Empty;

        public ICollection<User> Users { get; set; }
            = new List<User>();
    }
}
