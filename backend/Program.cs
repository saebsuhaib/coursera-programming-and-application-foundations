using backend.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.RateLimiting;
using System.Threading.RateLimiting;

// Create the web application
var builder = WebApplication.CreateBuilder(args);

// Connect the backend to the MySQL database
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySQL(builder.Configuration.GetConnectionString("DefaultConnection")!));

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddOpenApi();

// Configure cookie authentication
builder.Services.AddAuthentication(
    CookieAuthenticationDefaults.AuthenticationScheme
).AddCookie(options =>
{
    options.Cookie.Name = "MyNotesAppAuth";
    options.Cookie.HttpOnly = true;
    options.Cookie.SameSite = SameSiteMode.Strict;
    options.Cookie.SecurePolicy = builder.Environment.IsDevelopment()
        ? CookieSecurePolicy.SameAsRequest
        : CookieSecurePolicy.Always;

    options.ExpireTimeSpan = TimeSpan.FromHours(8);
});

builder.Services.AddAuthorization();

// Limit repeated authentication requests
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = 429;

    options.AddFixedWindowLimiter("auth", limiter =>
    {
        limiter.PermitLimit = 10;
        limiter.Window = TimeSpan.FromMinutes(1);
        limiter.QueueLimit = 0;
    });
});

var app = builder.Build();

// Create the database tables if they do not exist

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

// Enable OpenAPI during development
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// Configure HTTPS and routing
app.UseHttpsRedirection();
app.UseRouting();

// Protect state-changing API requests against CSRF
app.Use(async (context, next) =>
{
    var method = context.Request.Method;

    if (context.Request.Path.StartsWithSegments("/api") &&
        method != "GET" &&
        method != "HEAD" &&
        method != "OPTIONS")
    {
        if (context.Request.Headers["X-CSRF-Protection"] != "1")
        {
            context.Response.StatusCode = 403;

            await context.Response.WriteAsJsonAsync(new
            {
                message = "CSRF protection header missing."
            });

            return;
        }
    }

    await next();
});

app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();

// Serve the React frontend
app.UseDefaultFiles();
app.UseStaticFiles();

// Map the API endpoints
app.MapControllers();

// Serve the React application
app.MapFallbackToFile("index.html");

// Start the server
app.Run();