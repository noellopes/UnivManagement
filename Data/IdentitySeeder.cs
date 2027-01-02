using Microsoft.AspNetCore.Identity;

namespace UnivManagement.Data {
    public class IdentitySeeder {
        private const string ADMIN_ROLE = "Admin";
        public const string SERVICOS_ACADEMICOS_ROLE = "Servicos_Academicos";
        public const string PROFESSOR_ROLE = "Professor";
        public const string ALUNO_ROLE = "Aluno";

        public static void SeedRoles(RoleManager<IdentityRole> roleManager) {
            EnsureRoleIsCreatedAsync(roleManager, ADMIN_ROLE).Wait();
            EnsureRoleIsCreatedAsync(roleManager, SERVICOS_ACADEMICOS_ROLE).Wait();
            EnsureRoleIsCreatedAsync(roleManager, PROFESSOR_ROLE).Wait();
            EnsureRoleIsCreatedAsync(roleManager, ALUNO_ROLE).Wait();
        }

        public static void SeedDefaultAdmin(UserManager<IdentityUser> userManager) {
            EnsureUserIsCreatedAsync(userManager, "admin@upg.pt", "Secret123!", [ADMIN_ROLE]).Wait();
        }

        public static void SeedUsers(UserManager<IdentityUser> userManager) {
            // Serviços Académicos
            EnsureUserIsCreatedAsync(userManager, "servicos@upg.pt", "Secret123!", [SERVICOS_ACADEMICOS_ROLE]).Wait();
            EnsureUserIsCreatedAsync(userManager, "beatriz.rocha@upg.pt", "Secret123!", [SERVICOS_ACADEMICOS_ROLE]).Wait();

            // Professor
            EnsureUserIsCreatedAsync(userManager, "professor@upg.pt", "Secret123!", [PROFESSOR_ROLE]).Wait();
            EnsureUserIsCreatedAsync(userManager, "carlos.santos@upg.pt", "Secret123!", [PROFESSOR_ROLE]).Wait();

            // Aluno (idealmente usa o mesmo email que tens na tabela Student do SeedData)
            EnsureUserIsCreatedAsync(userManager, "ana.silva@upg.pt", "Secret123!", [ALUNO_ROLE]).Wait();
            EnsureUserIsCreatedAsync(userManager, "bruno.costa@upg.pt", "Secret123!", [ALUNO_ROLE]).Wait();
            EnsureUserIsCreatedAsync(userManager, "carla.mendes@upg.pt", "Secret123!", [ALUNO_ROLE]).Wait();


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
