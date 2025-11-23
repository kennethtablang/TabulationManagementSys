using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TabulationManagementSys.Models
{
    public class Round : BaseEntity
    {
        [Required]
        public Guid ContestId { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } // Preliminaries, Semi-Finals, Finals

        [MaxLength(500)]
        public string Description { get; set; }

        public int RoundNumber { get; set; }
        public DateTime? StartTime { get; set; }
        public DateTime? EndTime { get; set; }

        [Required]
        [MaxLength(50)]
        public string Status { get; set; } // Pending, Active, Completed

        public int NumberOfQualifiers { get; set; } // How many advance to next round

        // Navigation Properties
        [ForeignKey("ContestId")]
        public Contest Contest { get; set; }
        public ICollection<RoundContestant> RoundContestants { get; set; }
    }
}
