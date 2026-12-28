using Microsoft.AspNetCore.Identity;

namespace UnivManagement.Data {
    public class IdentitySeeder {
        private const string ADMIN_ROLE = "Admin";

        public static void SeedRoles(RoleManager<IdentityRole> roleManager) {
            EnsureRoleIsCreatedAsync(roleManager, ADMIN_ROLE).Wait();
        }

        public static void SeedDefaultAdmin(UserManager<IdentityUser> userManager) {
            EnsureUserIsCreatedAsync(userManager, "admin@upg.pt", "Secret123!", [ADMIN_ROLE]).Wait();
        }

        public static void SeedUsers(UserManager<IdentityUser> userManager) {
            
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
