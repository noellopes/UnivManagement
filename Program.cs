using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using UnivManagement.Data;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("UniversityConnection")
    ?? throw new InvalidOperationException("Connection string 'UniversityConnection' not found.");
builder.Services.AddDbContext<UniversityDbContext>(options =>
    options.UseSqlServer(connectionString));

connectionString = builder.Configuration.GetConnectionString("UsersConnection")
    ?? throw new InvalidOperationException("Connection string 'UsersConnection' not found.");
builder.Services.AddDbContext<ApplicationUsersDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.AddIdentity<IdentityUser, IdentityRole>(options =>
{
    // Sign in
    options.SignIn.RequireConfirmedAccount = false;

    // Password
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = true;
    options.Password.RequiredLength = 8;
    options.Password.RequiredUniqueChars = 6;
    options.Password.RequireNonAlphanumeric = true;

    // Lockout
    options.Lockout.AllowedForNewUsers = true;
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(30);
    options.Lockout.MaxFailedAccessAttempts = 3;

    options.User.RequireUniqueEmail = true;
})
    .AddEntityFrameworkStores<ApplicationUsersDbContext>()
    .AddDefaultUI();

builder.Services.AddControllersWithViews();

var app = builder.Build();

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

        var db = serviceProvider.GetRequiredService<UniversityDbContext>();
        SeedData.Populate(db);
    }
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication(); // obrigatório antes do UseAuthorization
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapRazorPages()
   .WithStaticAssets();

app.Run();