using Microsoft.AspNetCore.Identity;

namespace UnivManagement.Data {
    public class IdentitySeeder {
        private const string ADMIN = "Admin";
        private const string ADMIN_CANTINA = "AdminCantina";
        private const string GESTOR_CANTINA = "GestorCantina";
        private const string CLIENTE_CANTINA = "ClienteCantina";

        public static void SeedRoles(RoleManager<IdentityRole> roleManager) {
            EnsureRoleIsCreatedAsync(roleManager, ADMIN).Wait();
            EnsureRoleIsCreatedAsync(roleManager, ADMIN_CANTINA).Wait();
            EnsureRoleIsCreatedAsync(roleManager, GESTOR_CANTINA).Wait();
            EnsureRoleIsCreatedAsync(roleManager, CLIENTE_CANTINA).Wait();
        }


        
        public static void SeedDefaultAdmin(UserManager<IdentityUser> userManager) {
            EnsureUserIsCreatedAsync(userManager, "admin@upg.pt", "Secret123!", [ADMIN]).Wait();

            EnsureUserIsCreatedAsync(userManager, "cantinaAdmin@upg.pt", "Secret123!", [ADMIN_CANTINA]).Wait();
        }

        public static void SeedUsers(UserManager<IdentityUser> userManager) {
            EnsureUserIsCreatedAsync(userManager, "ana.silva@upg.pt", "Secret123!", [CLIENTE_CANTINA]).Wait();
        }
        public static void SeedManagers(UserManager<IdentityUser> userManager)
        {
            EnsureUserIsCreatedAsync(userManager, "cantinaGestor@upg.pt", "Secret123!", [GESTOR_CANTINA]).Wait();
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

        public static void SeedFuncionarios(UserManager<IdentityUser> userManager, UniversityDbContext db)
        {
            var emails = db.Funcionario.Select(f => f.Email).ToList();

            foreach (var email in emails)
            {
                EnsureUserIsCreatedAsync(userManager, email, "Secret123!", [CLIENTE_CANTINA]).Wait();
            }
        }

    }
}
