using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Scotty_Care.Data;

var builder = WebApplication.CreateBuilder(args);

// Database Connection
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

// Identity Configuration with Roles
builder.Services.AddIdentity<IdentityUser, IdentityRole>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

// Add services to the container
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Create default application roles and assign user roles
using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider
        .GetRequiredService<RoleManager<IdentityRole>>();

    var userManager = scope.ServiceProvider
        .GetRequiredService<UserManager<IdentityUser>>();

    string[] roles = { "Admin", "Owner", "Buyer" };

    foreach (var role in roles)
    {
        if (!await roleManager.RoleExistsAsync(role))
        {
            await roleManager.CreateAsync(new IdentityRole(role));
        }
    }

    // Arooj: Admin + Owner
    var adminUser = await userManager.FindByEmailAsync(
        "aroojf0tima@gmail.com");

    if (adminUser != null)
    {
        if (!await userManager.IsInRoleAsync(adminUser, "Admin"))
        {
            await userManager.AddToRoleAsync(adminUser, "Admin");
        }

        if (!await userManager.IsInRoleAsync(adminUser, "Owner"))
        {
            await userManager.AddToRoleAsync(adminUser, "Owner");
        }
    }

    // Alishba: Admin + Owner
    var secondAdmin = await userManager.FindByEmailAsync(
        "alishba.ashraf.hashmi@gmail.com");

    if (secondAdmin != null)
    {
        if (!await userManager.IsInRoleAsync(secondAdmin, "Admin"))
        {
            await userManager.AddToRoleAsync(secondAdmin, "Admin");
        }

        if (!await userManager.IsInRoleAsync(secondAdmin, "Owner"))
        {
            await userManager.AddToRoleAsync(secondAdmin, "Owner");
        }

        // Remove Buyer role if previously assigned by mistake
        if (await userManager.IsInRoleAsync(secondAdmin, "Buyer"))
        {
            await userManager.RemoveFromRoleAsync(secondAdmin, "Buyer");
        }
    }
}

// Configure HTTP request pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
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

app.Run();