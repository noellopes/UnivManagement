using System.Security.Claims;

namespace UnivManagement.Models.AccommodationManagement
{
    /// <summary>
    /// Role names used by the Accommodation module (Group 5) and a helper to check them.
    /// The comma separated constants can be used directly in [Authorize(Roles = ...)].
    /// </summary>
    public static class AccommodationRoles
    {
        public const string Admin = "Admin";
        public const string Funcionario = "Funcionario";
        public const string Student = "Student";

        /// <summary>Admin or Funcionario.</summary>
        public const string Staff = Admin + "," + Funcionario;

        /// <summary>Admin, Funcionario or Student.</summary>
        public const string All = Admin + "," + Funcionario + "," + Student;

        /// <summary>True when the user is an Admin or a Funcionario.</summary>
        public static bool IsStaff(this ClaimsPrincipal user)
        {
            return user.IsInRole(Admin) || user.IsInRole(Funcionario);
        }
    }
}
