
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using UnivManagement.Data;
using UnivManagement.Models;

var builder = WebApplication.CreateBuilder(args);

// Base de dados dos departamentos e docentes
var connectionString = builder.Configuration.GetConnectionString("UniversityConnection")
    ?? throw new InvalidOperationException("Connection string 'UniversityConnection' not found.");

builder.Services.AddDbContext<UniversityDbContext>(options =>
    options.UseSqlServer(connectionString));

// Base de dados das contas dos utilizadores
connectionString = builder.Configuration.GetConnectionString("UsersConnection")
    ?? throw new InvalidOperationException("Connection string 'UsersConnection' not found.");

builder.Services.AddDbContext<ApplicationUsersDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddDatabaseDeveloperPageExceptionFilter();

// Configuração do Identity
builder.Services.AddIdentity<IdentityUser, IdentityRole>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;

    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = true;
    options.Password.RequiredLength = 8;
    options.Password.RequiredUniqueChars = 6;
    options.Password.RequireNonAlphanumeric = true;

    options.Lockout.AllowedForNewUsers = true;
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(30);
    options.Lockout.MaxFailedAccessAttempts = 3;

    options.User.RequireUniqueEmail = true;
})
.AddEntityFrameworkStores<ApplicationUsersDbContext>()
.AddDefaultUI()
.AddDefaultTokenProviders();

builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}
using (var servicesScope = app.Services.CreateScope())
{
    var serviceProvider = servicesScope.ServiceProvider;

    var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    SeedData.PopulateRoles(roleManager);

    var userManager = serviceProvider.GetRequiredService<UserManager<IdentityUser>>();
    SeedData.PopulateDefaultAdmin(userManager);

    if (app.Environment.IsDevelopment())
    {
        SeedData.PopulateUsers(userManager);

        var db = serviceProvider.GetService<UniversityDbContext>();
        SeedData.Populate(db);
    }
}
app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapRazorPages()
   .WithStaticAssets();

app.Run();
