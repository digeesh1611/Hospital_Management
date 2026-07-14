using Microsoft.AspNetCore.Authentication.Cookies;
using CogMediHospitalManagementSystem.Services;
using CogMediHospitalManagementSystem.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<AppDbContext>(options =>options.UseSqlServer(builder.Configuration.GetConnectionString("MyConn")));
// Register the Central Hospital Service as scoped so it can use DbContext
builder.Services.AddScoped<HospitalService>();


// Configure Cookie-based Authentication for Role-Based Access Control (RBAC)
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/"; // Redirect to homepage portal hub if unauthorized
        options.AccessDeniedPath = "/";
        options.ExpireTimeSpan = TimeSpan.FromHours(2);
    });

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios.
    app.UseHsts();
}

// Run the app on a single HTTP URL and serve static files only (no automatic HTTPS redirection)
// This avoids Kestrel listening on both HTTP and HTTPS during development.
builder.WebHost.UseUrls("http://localhost:3000");

// Do not force HTTPS redirection for a static-only local development scenario.
// If you want HTTPS later, remove the line above and re-enable UseHttpsRedirection.
app.UseStaticFiles();

// Serve default files (index.html) from wwwroot when present
app.UseDefaultFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

// Enable attribute routed controllers
app.MapControllers();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
