using AracKiralama.Components;
using AracKiralama.Data;
using AracKiralama.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents().AddInteractiveServerComponents();

// Veritabanı
builder.Services.AddDbContextFactory<ApplicationDbContext>(
    o => o.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")),
    ServiceLifetime.Scoped);

// Giriş ve roller
builder.Services.AddIdentity<ApplicationUser, IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>();
builder.Services.ConfigureApplicationCookie(o =>
{
    o.LoginPath = "/login";
    o.AccessDeniedPath = "/";
});
builder.Services.AddAuthorization();
builder.Services.AddCascadingAuthenticationState();

builder.Services.AddScoped<CurrentUser>();
builder.Services.AddScoped<CarService>();
builder.Services.AddScoped<ReservationService>();
builder.Services.AddScoped<MaintenanceService>();
builder.Services.AddScoped<BookingStateService>();

var app = builder.Build();

await DbSeeder.SeedAsync(app.Services, app.Environment.WebRootPath);

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>().AddInteractiveServerRenderMode();

app.MapPost("/auth/login", async ([FromForm] string email, [FromForm] string password,
    SignInManager<ApplicationUser> signIn) =>
{
    var result = await signIn.PasswordSignInAsync(email, password, false, false);
    return Results.LocalRedirect(result.Succeeded ? "/cars" : "/login?hata=1");
});

app.MapPost("/auth/register", async ([FromForm] string fullName, [FromForm] string email,
    [FromForm] string password, UserManager<ApplicationUser> users,
    SignInManager<ApplicationUser> signIn) =>
{
    var user = new ApplicationUser { UserName = email, Email = email, FullName = fullName };
    var result = await users.CreateAsync(user, password);
    if (!result.Succeeded) return Results.LocalRedirect("/register?hata=1");

    await users.AddToRoleAsync(user, "Customer");
    await signIn.SignInAsync(user, false);
    return Results.LocalRedirect("/cars");
});

app.MapPost("/auth/logout", async (HttpContext http, SignInManager<ApplicationUser> signIn) =>
{
    await http.Request.ReadFormAsync();
    await signIn.SignOutAsync();
    return Results.LocalRedirect("/");
});

app.Run();
