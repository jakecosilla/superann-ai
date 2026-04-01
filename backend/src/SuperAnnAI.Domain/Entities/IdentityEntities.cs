using Microsoft.AspNetCore.Identity;

namespace SuperAnnAI.Domain.Entities
{
    public class ApplicationUser : IdentityUser
    {
        public Guid? TenantId { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
    }

    public static class AppRoles
    {
        public const string SuperAdmin = "SuperAdmin";
        public const string EmployerAdmin = "EmployerAdmin";
        public const string PayrollManager = "PayrollManager";
        public const string Employee = "Employee";
        public const string Auditor = "Auditor";
    }
}
