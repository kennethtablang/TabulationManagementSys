using DocumentFormat.OpenXml.Drawing;
using System.ComponentModel.DataAnnotations;
using System.Reflection.Metadata;

namespace TabulationManagementSys.Models
{
    public class Contest : BaseEntity
    {
        [Required]
        [MaxLength(200)]
        public string Name { get; set; }

        [MaxLength(1000)]
        public string Description { get; set; }

        [Required]
        [MaxLength(100)]
        public string ContestType { get; set; } // Pageant, Singing, Dance, Cheerdance, etc.

        public DateTime EventDate { get; set; }
        public string Venue { get; set; }
        public string? LogoUrl { get; set; }

        [Required]
        [MaxLength(50)]
        public string Status { get; set; } // Draft, Active, Ongoing, Completed, Archived

        public bool AllowTieBreaker { get; set; } = true;

        // Scoring Settings
        public int DecimalPlaces { get; set; } = 2;
        public bool ShowLiveResults { get; set; } = false;

        // Navigation Properties
        public ICollection<Category> Categories { get; set; }
        public ICollection<Contestant> Contestants { get; set; }
        public ICollection<JudgeAssignment> JudgeAssignments { get; set; }
        public ICollection<Round> Rounds { get; set; }
    }
}
