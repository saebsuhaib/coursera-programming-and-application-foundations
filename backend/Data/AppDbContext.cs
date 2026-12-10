using Microsoft.EntityFrameworkCore;
using backend.Models;

namespace backend.Data;

// Manages communication between the backend and database
public class AppDbContext : DbContext
{
    // Pass the database configuration to Entity Framework
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    // Represents the Notes table in the database
    public DbSet<Note> Notes { get; set; }
}