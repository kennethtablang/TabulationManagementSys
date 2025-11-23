namespace TabulationManagementSys.Models
{
    public class JwtSettings
    {
        public string SecretKey { get; set; } = string.Empty;
        public int ExpirationInMinutes { get; set; } = 60;
        public string Issuer { get; set; } = "TabulationSystem";
        public string Audience { get; set; } = "TabulationSystemUsers";
    }
}
