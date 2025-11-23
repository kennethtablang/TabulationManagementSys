using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TabulationManagementSys.Models
{
    public class Category : BaseEntity 
    {
        [Required]
        public Guid ContestId { get; set; }

        [Required]
        [MaxLength(200)]
        public string Name { get; set; }

        [MaxLength(500)]
        public string Description { get; set; }

        [Range(0, 100)]
        public decimal WeightPercentage { get; set; } // For weighted scoring

        public int OrderIndex { get; set; }
        public bool IsActive { get; set; } = true;

        // Navigation Properties
        [ForeignKey("ContestId")]
        public Contest Contest { get; set; }
        public ICollection<Criterion> Criteria { get; set; }
        public ICollection<Score> Scores { get; set; }
    }
}
