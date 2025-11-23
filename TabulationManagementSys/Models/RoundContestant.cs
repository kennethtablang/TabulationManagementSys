using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TabulationManagementSys.Models
{
    public class RoundContestant : BaseEntity
    {
        [Required]
        public Guid RoundId { get; set; }

        [Required]
        public Guid ContestantId { get; set; }

        public bool HasAdvanced { get; set; } = false;
        public int? FinalRank { get; set; }
        public decimal? TotalScore { get; set; }

        // Navigation Properties
        [ForeignKey("RoundId")]
        public Round Round { get; set; }

        [ForeignKey("ContestantId")]
        public Contestant Contestant { get; set; }
    }
}
