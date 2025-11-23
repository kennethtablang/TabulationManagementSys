using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TabulationManagementSys.Models
{
    public class Contestant : BaseEntity
    {
        [Required]
        public Guid ContestId { get; set; }

        [Required]
        [MaxLength(100)]
        public string ContestantNumber { get; set; }

        [Required]
        [MaxLength(200)]
        public string FullName { get; set; }

        public int? Age { get; set; }

        [MaxLength(100)]
        public string? Hometown { get; set; }

        [MaxLength(500)]
        public string? Bio { get; set; }

        // Photo Storage
        public byte[]? PhotoData { get; set; } // Store image as binary data

        [MaxLength(100)]
        public string? PhotoFileName { get; set; }

        [MaxLength(50)]
        public string? PhotoContentType { get; set; } // e.g., image/jpeg, image/png

        public long? PhotoFileSize { get; set; } // Size in bytes

        public int OrderIndex { get; set; }
        public bool IsActive { get; set; } = true;
        public bool IsDisqualified { get; set; } = false;
        public string? DisqualificationReason { get; set; }

        // Navigation Properties
        [ForeignKey("ContestId")]
        public Contest Contest { get; set; }
        public ICollection<Score> Scores { get; set; }
    }
}
