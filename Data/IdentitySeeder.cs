using Microsoft.AspNetCore.Identity;

namespace UnivManagement.Data {
    public class IdentitySeeder {
        public const string ADMIN_ROLE = "Admin";
        public const string STUDENT_ROLE = "Student";
        public const string TEACHER_ROLE = "Teacher";
        public const string EMPLOYEE_ROLE = "Employee";
        public const string STAFF_ROLES = EMPLOYEE_ROLE + "," + ADMIN_ROLE;
        public const string ALL_ROLES = ADMIN_ROLE + "," + STUDENT_ROLE + "," + TEACHER_ROLE + "," + EMPLOYEE_ROLE;
        private const string DEMO_PASSWORD = "Secret123!";

        public static void SeedRoles(RoleManager<IdentityRole> roleManager) {
            EnsureRoleIsCreatedAsync(roleManager, ADMIN_ROLE).Wait();
            EnsureRoleIsCreatedAsync(roleManager, STUDENT_ROLE).Wait();
            EnsureRoleIsCreatedAsync(roleManager, TEACHER_ROLE).Wait();
            EnsureRoleIsCreatedAsync(roleManager, EMPLOYEE_ROLE).Wait();
        }

        public static void SeedDefaultAdmin(UserManager<IdentityUser> userManager) {
            EnsureUserIsCreatedAsync(userManager, "admin@upg.pt", "Secret123!", [ADMIN_ROLE]).Wait();
        }

        public static void SeedUsers(UserManager<IdentityUser> userManager) {
            EnsureUserIsCreatedAsync(userManager, "ana.silva@uni.pt", DEMO_PASSWORD, [STUDENT_ROLE]).Wait();
            EnsureUserIsCreatedAsync(userManager, "ana.silva@upg.pt", DEMO_PASSWORD, [EMPLOYEE_ROLE]).Wait();
            EnsureUserIsCreatedAsync(userManager, "carlos.santos@upg.pt", DEMO_PASSWORD, [EMPLOYEE_ROLE]).Wait();
            EnsureUserIsCreatedAsync(userManager, "helena.marques@upg.pt", DEMO_PASSWORD, [TEACHER_ROLE]).Wait();
        }

        private static async Task EnsureRoleIsCreatedAsync(RoleManager<IdentityRole> roleManager, string role) {
            if (await roleManager.RoleExistsAsync(role)) return;

            await roleManager.CreateAsync(new IdentityRole(role));
        }

        private static async Task EnsureUserIsCreatedAsync(UserManager<IdentityUser> userManager, string username, string password, string[] roles) {
            IdentityUser? user = await userManager.FindByNameAsync(username);

            if (user == null) {
                user = new IdentityUser { UserName = username, Email = username };
                await userManager.CreateAsync(user, password);
            }

            foreach (var role in roles) {
                if (!(await userManager.IsInRoleAsync(user, role))) {
                    await userManager.AddToRoleAsync(user, role);
                }
            }
        }
    }
}
