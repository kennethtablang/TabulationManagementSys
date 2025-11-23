using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TabulationManagementSys.Models
{
    public class JudgeAssignment : BaseEntity
    {
        [Required]
        public Guid ContestId { get; set; }

        [Required]
        public string JudgeId { get; set; } // Changed to string for IdentityUser.Id

        [Required]
        [MaxLength(100)]
        public string JudgeCode { get; set; } // Unique code for judge (e.g., J001, J002)

        public bool CanAccessResults { get; set; } = false;
        public bool IsActive { get; set; } = true;

        // For specific category assignments
        public Guid? AssignedCategoryId { get; set; }

        // Navigation Properties
        [ForeignKey("ContestId")]
        public Contest Contest { get; set; }

        [ForeignKey("JudgeId")]
        public ApplicationUser Judge { get; set; }

        [ForeignKey("AssignedCategoryId")]
        public Category AssignedCategory { get; set; }

        public ICollection<Score> Scores { get; set; }
    }
}
