using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TabulationManagementSys.Models
{
    public class ContestResult : BaseEntity
    {
        [Required]
        public Guid ContestId { get; set; }

        [Required]
        public Guid ContestantId { get; set; }

        public Guid? RoundId { get; set; }

        [Required]
        public int Rank { get; set; }

        [Required]
        public decimal TotalScore { get; set; }

        public decimal? AverageScore { get; set; }

        [MaxLength(50)]
        public string Award { get; set; } // Winner, 1st Runner-up, 2nd Runner-up, etc.

        public bool IsFinalResult { get; set; } = false;

        // Navigation Properties
        [ForeignKey("ContestId")]
        public Contest Contest { get; set; }

        [ForeignKey("ContestantId")]
        public Contestant Contestant { get; set; }

        [ForeignKey("RoundId")]
        public Round Round { get; set; }
    }
}
