using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TabulationManagementSys.Models
{
    public class Score : BaseEntity
    {
        [Required]
        public Guid ContestantId { get; set; }

        [Required]
        public Guid JudgeAssignmentId { get; set; }

        [Required]
        public Guid CategoryId { get; set; }

        public Guid? CriterionId { get; set; } // Null if scoring entire category

        public Guid? RoundId { get; set; }

        [Required]
        public decimal ScoreValue { get; set; }

        [MaxLength(500)]
        public string? Comments { get; set; }

        public DateTime ScoredAt { get; set; } = DateTime.UtcNow;
        public bool IsLocked { get; set; } = false; // Prevent editing after locking

        // Navigation Properties
        [ForeignKey("ContestantId")]
        public Contestant Contestant { get; set; }

        [ForeignKey("JudgeAssignmentId")]
        public JudgeAssignment JudgeAssignment { get; set; }

        [ForeignKey("CategoryId")]
        public Category Category { get; set; }

        [ForeignKey("CriterionId")]
        public Criterion Criterion { get; set; }

        [ForeignKey("RoundId")]
        public Round Round { get; set; }
    }
}
