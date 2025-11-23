using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TabulationManagementSys.Models
{
    public class AuditLog : BaseEntity
    {
        [Required]
        public string UserId { get; set; } // Changed to string for IdentityUser.Id

        [Required]
        [MaxLength(100)]
        public string Action { get; set; } // Create, Update, Delete, View, Score

        [Required]
        [MaxLength(100)]
        public string EntityType { get; set; }

        public Guid? EntityId { get; set; }

        [MaxLength(2000)]
        public string Details { get; set; }

        [MaxLength(50)]
        public string IpAddress { get; set; }

        // Navigation Properties
        [ForeignKey("UserId")]
        public ApplicationUser User { get; set; }
    }
}
