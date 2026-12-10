using backend.Data;
using Microsoft.EntityFrameworkCore;

// Create the web application
var builder = WebApplication.CreateBuilder(args);

// Connect the backend to the MySQL database
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySQL(builder.Configuration.GetConnectionString("DefaultConnection")!));

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddOpenApi();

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

// Configure HTTPS and authorization
app.UseHttpsRedirection();
app.UseAuthorization();

// Map the API endpoints
app.MapControllers();

// Start the server
app.Run();
