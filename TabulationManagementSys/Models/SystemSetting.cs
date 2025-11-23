using System.ComponentModel.DataAnnotations;

namespace TabulationManagementSys.Models
{
    public class SystemSetting : BaseEntity
    {
        [Required]
        [MaxLength(100)]
        public string SettingKey { get; set; }

        [Required]
        public string SettingValue { get; set; }

        [MaxLength(500)]
        public string Description { get; set; }

        [MaxLength(50)]
        public string Category { get; set; } // General, Scoring, Security, etc.
    }
}
