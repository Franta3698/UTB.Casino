<<<<<<< HEAD
﻿using Microsoft.AspNetCore.Identity;
=======
using Microsoft.AspNetCore.Identity;
>>>>>>> 0ceb6d8aef38cbfa368dc46f2dcd2d47c9b217aa
using Microsoft.EntityFrameworkCore;
using UTB.Casino.Application.Abstraction;
using UTB.Casino.Application.Implementation;
using UTB.Casino.Domain.Entities;
using UTB.Casino.Domain.Entities.Interfaces.Repository;
using UTB.Casino.Infrastructure.Database;
using UTB.Casino.Infrastructure.Identity;
using UTB.Casino.Infrastructure.Repository;

var builder = WebApplication.CreateBuilder(args);

// MVC a uživatelská session pro dočasné nastavení her
<<<<<<< HEAD
builder.Services.AddControllersWithViews(options =>
{
    options.ModelBinderProviders.Insert(0, new UTB.Casino.Web.ModelBinding.FlexibleDecimalModelBinderProvider());
});
=======
builder.Services.AddControllersWithViews();
>>>>>>> 0ceb6d8aef38cbfa368dc46f2dcd2d47c9b217aa
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.IdleTimeout = TimeSpan.FromHours(8);
});

// Databáze
builder.Services.AddDbContext<CasinoDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection")));

// ASP.NET Core Identity
builder.Services.AddIdentity<User, Role>(options =>
{
    options.Password.RequiredLength = 8;
    options.Password.RequireDigit = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireNonAlphanumeric = false;

    options.Lockout.MaxFailedAccessAttempts = 5;
})
.AddEntityFrameworkStores<CasinoDbContext>()
.AddDefaultTokenProviders();

// Nastavení přihlašování
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/AccessDenied";
});

// Repository
builder.Services.AddScoped<IGameRepository, GameRepository>();
builder.Services.AddScoped<IAccountRepository, AccountRepository>();
builder.Services.AddScoped<IGameSessionRepository, GameSessionRepository>();
builder.Services.AddScoped<ITransactionRepository, TransactionRepository>();
builder.Services.AddScoped<IBonusRepository, BonusRepository>();

// Aplikační služby
builder.Services.AddScoped<IGameAppService, GameAppService>();
builder.Services.AddScoped<IAccountAppService, AccountAppService>();
builder.Services.AddScoped<IGameSessionAppService, GameSessionAppService>();
builder.Services.AddScoped<IAuthenticationAppService, AuthenticationAppService>();
builder.Services.AddScoped<IAdminDataService, AdminDataService>();
builder.Services.AddScoped<IAdminUserService, AdminUserService>();


var app = builder.Build();

// HTTP pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseSession();

app.UseAuthentication();
app.UseAuthorization();

// Routování oblastí a běžných controllerů
app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// Inicializace výchozích dat
await InitializeDatabaseAsync(app);

app.Run();

// Inicializace databáze, rolí, her a administrátora

static async Task InitializeDatabaseAsync(WebApplication app)
{
    using var scope = app.Services.CreateScope();

    var services = scope.ServiceProvider;

    var db = services.GetRequiredService<CasinoDbContext>();
    var roleManager = services.GetRequiredService<RoleManager<Role>>();
    var userManager = services.GetRequiredService<UserManager<User>>();

    // Výchozí role
    await EnsureRoleExistsAsync(roleManager, "Admin");
    await EnsureRoleExistsAsync(roleManager, "Player");

    // Výchozí hry
    if (!await db.Games.AnyAsync())
    {
        db.Games.AddRange(
            new Game
            {
                Name = "Ruleta",
                Description = "Evropská ruleta – tipujte číslo nebo barvu.",
                Cost = 1m,
                IsActive = true
            },
            new Game
            {
                Name = "Automaty",
                Description = "Tři válce a výherní kombinace.",
                Cost = 1m,
                IsActive = true
            },
            new Game
            {
                Name = "Kostky",
                Description = "Tipněte si součet dvou kostek.",
                Cost = 1m,
                IsActive = true
            });

        await db.SaveChangesAsync();
    }

    // Volitelné vytvoření administrátorského účtu
    var adminEmail = app.Configuration["AdminSeed:Email"];
    var adminPassword = app.Configuration["AdminSeed:Password"];

    if (string.IsNullOrWhiteSpace(adminEmail) &&
        string.IsNullOrWhiteSpace(adminPassword))
    {
        return;
    }

    if (string.IsNullOrWhiteSpace(adminEmail) ||
        string.IsNullOrWhiteSpace(adminPassword))
    {
        throw new InvalidOperationException(
            "Pro vytvoření administrátora je nutné zadat e-mail i heslo.");
    }

    var admin = await userManager.FindByEmailAsync(adminEmail);

    // Vytvoření administrátora, pokud ještě neexistuje
    if (admin == null)
    {
        admin = new User
        {
            UserName = adminEmail,
            Email = adminEmail,
            EmailConfirmed = true,
            FirstName = "System",
            LastName = "Administrator"
        };

        var createResult = await userManager.CreateAsync(admin, adminPassword);

        if (!createResult.Succeeded)
        {
            var errors = string.Join(
                "; ",
                createResult.Errors.Select(error => error.Description));

            throw new InvalidOperationException(
                $"Administrátora se nepodařilo vytvořit: {errors}");
        }
    }

    // Kontrola přiřazení role Admin
    if (!await userManager.IsInRoleAsync(admin, "Admin"))
    {
        var roleResult = await userManager.AddToRoleAsync(admin, "Admin");

        if (!roleResult.Succeeded)
        {
            var errors = string.Join(
                "; ",
                roleResult.Errors.Select(error => error.Description));

            throw new InvalidOperationException(
                $"Administrátorovi se nepodařilo přiřadit roli: {errors}");
        }
    }

    // Kontrola existence herního účtu
    var accountExists = await db.Accounts
        .AnyAsync(account => account.UserId == admin.Id);

    if (!accountExists)
    {
        db.Accounts.Add(new Account
        {
            UserId = admin.Id,
            Balance = 10000m,
            Currency = "CZK"
        });

        await db.SaveChangesAsync();
    }
}

// Vytvoření role, pokud ještě neexistuje

static async Task EnsureRoleExistsAsync(
    RoleManager<Role> roleManager,
    string roleName)
{
    if (await roleManager.RoleExistsAsync(roleName))
    {
        return;
    }

    var result = await roleManager.CreateAsync(new Role(roleName));

    if (!result.Succeeded)
    {
        var errors = string.Join(
            "; ",
            result.Errors.Select(error => error.Description));

        throw new InvalidOperationException(
            $"Nepodařilo se vytvořit roli {roleName}: {errors}");
    }
}