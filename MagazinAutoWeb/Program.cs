using MagazinAutoWeb.Data;
using MagazinAutoWeb.Models;
using MagazinAutoWeb.Repositories;
using MagazinAutoWeb.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// 1. Conexiunea la baza de date
builder.Services.AddDbContext<MagazinAutoContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// 2. Configurare Identity cu roluri
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options => {
    options.Password.RequireDigit = false;
    options.Password.RequiredLength = 6;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
})
.AddEntityFrameworkStores<MagazinAutoContext>()
.AddDefaultTokenProviders();

// 3. Înregistrare Repository și Servicii
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
builder.Services.AddScoped<IProdusService, ProdusService>();
builder.Services.AddScoped<IAccountService, AccountService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<IFurnizorService, FurnizorService>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<IImageStorageService, ImageStorageService>();

// 4. Activare MVC (Controllers + Views)
builder.Services.AddControllersWithViews();

// 5. Sesiune - folosită pentru coșul de cumpărături
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options => {
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

var app = builder.Build();

// La pornire: aplicăm migrațiile în așteptare și pregătim rolurile
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<MagazinAutoContext>();
    await context.Database.MigrateAsync();

    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

    // 1. Creăm rolurile dacă nu există
    string[] roleNames = { "Admin", "Client" };
    foreach (var roleName in roleNames)
    {
        if (!await roleManager.RoleExistsAsync(roleName))
        {
            await roleManager.CreateAsync(new IdentityRole(roleName));
        }
    }

    // 2. Contul cu email-ul din appsettings.json ("AdminSettings:Email") primește rolul de Admin
    var adminEmail = app.Configuration["AdminSettings:Email"];
    if (!string.IsNullOrEmpty(adminEmail))
    {
        var adminUser = await userManager.FindByEmailAsync(adminEmail);
        if (adminUser != null && !await userManager.IsInRoleAsync(adminUser, "Admin"))
        {
            await userManager.AddToRoleAsync(adminUser, "Admin");
        }
    }
}

// Configurare pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles(); // Pentru CSS, JS, Imagini

app.UseSession();

app.UseRouting();

app.UseAuthentication(); // Login
app.UseAuthorization();  // Roluri

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
