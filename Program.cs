using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ClinicaDentistas.Data;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(connectionString));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.AddDefaultIdentity<IdentityUser>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
    options.Password.RequireDigit = true;
    options.Password.RequiredLength = 6;
    options.Password.RequireNonAlphanumeric = false;
})
.AddRoles<IdentityRole>()
.AddEntityFrameworkStores<ApplicationDbContext>();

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

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapGet("/Identity/Account/Register", context =>
{
    context.Response.Redirect("/Identity/Account/Login");
    return Task.CompletedTask;
});
app.MapPost("/Identity/Account/Register", context =>
{
    context.Response.Redirect("/Identity/Account/Login");
    return Task.CompletedTask;
});

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
app.MapRazorPages();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    db.Database.Migrate();

    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();

    foreach (var role in new[] { "Admin", "Recepcionista", "Dentista", "Paciente" })
    {
        if (!await roleManager.RoleExistsAsync(role))
            await roleManager.CreateAsync(new IdentityRole(role));
    }

    const string adminEmail = "admin@clinica.com";
    if (await userManager.FindByEmailAsync(adminEmail) is null)
    {
        var admin = new IdentityUser { UserName = adminEmail, Email = adminEmail, EmailConfirmed = true };
        await userManager.CreateAsync(admin, "Admin@123");
        await userManager.AddToRoleAsync(admin, "Admin");
    }

    // Seed dentistas iniciais
    var dentistasIniciais = new[]
    {
        (email: "carlos@clinica.pt", senha: "Dentista@OMD12345"),
        (email: "ana@clinica.pt",    senha: "Dentista@OMD54321"),
        (email: "paulo@clinica.pt",  senha: "Dentista@OMD99887"),
    };
    foreach (var (email, senha) in dentistasIniciais)
    {
        if (await userManager.FindByNameAsync(email) is null)
        {
            var u = new IdentityUser { UserName = email, Email = email, EmailConfirmed = true };
            await userManager.CreateAsync(u, senha);
            await userManager.AddToRoleAsync(u, "Dentista");
        }
    }

    // Seed pacientes iniciais
    var pacientesIniciais = new[]
    {
        (numUtente: "100000001", senha: "Utente@100000001"),
        (numUtente: "100000002", senha: "Utente@100000002"),
    };
    foreach (var (numUtente, senha) in pacientesIniciais)
    {
        if (await userManager.FindByNameAsync(numUtente) is null)
        {
            var u = new IdentityUser
            {
                UserName = numUtente,
                Email = $"{numUtente}@utente.clinica.local",
                EmailConfirmed = true
            };
            await userManager.CreateAsync(u, senha);
            await userManager.AddToRoleAsync(u, "Paciente");
        }
    }
}

app.Run();
