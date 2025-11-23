using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TabulationManagementSys.Models
{
    public class Criterion : BaseEntity
    {
        [Required]
        public Guid CategoryId { get; set; }

        [Required]
        [MaxLength(200)]
        public string Name { get; set; }

        [MaxLength(500)]
        public string Description { get; set; }

        [Range(0, 100)]
        public decimal WeightPercentage { get; set; }

        [Required]
        public decimal MaxScore { get; set; } // e.g., 10, 25, 50, 100

        public decimal MinScore { get; set; } = 0;
        public int OrderIndex { get; set; }
        public bool IsActive { get; set; } = true;

        // Navigation Properties
        [ForeignKey("CategoryId")]
        public Category Category { get; set; }
        public ICollection<Score> Scores { get; set; }
    }
}
