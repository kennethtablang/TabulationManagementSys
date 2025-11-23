using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TabulationManagementSys.Models
{
    public class SpecialAward : BaseEntity
    {
        [Required]
        public Guid ContestId { get; set; }

        [Required]
        [MaxLength(200)]
        public string AwardName { get; set; }

        [MaxLength(500)]
        public string Description { get; set; }

        public Guid? WinnerId { get; set; }

        public int OrderIndex { get; set; }

        // Navigation Properties
        [ForeignKey("ContestId")]
        public Contest Contest { get; set; }

        [ForeignKey("WinnerId")]
        public Contestant Winner { get; set; }
    }
}
