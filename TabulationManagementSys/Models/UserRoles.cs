namespace TabulationManagementSys.Models
{
    public static class UserRoles
    {
        public const string Admin = "Admin";
        public const string Tabulator = "Tabulator";
        public const string Judge = "Judge";

        public static List<string> GetAllRoles()
        {
            return new List<string> { Admin, Tabulator, Judge };
        }
    }
}
