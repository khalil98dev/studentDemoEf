using Microsoft.EntityFrameworkCore;

namespace StudentApp.DAL;

// The DbContext is the bridge between our C# classes and the database.
public class AppDbContext : DbContext
{
    public DbSet<Student> Students => Set<Student>();

    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        options.UseSqlServer(
            @"Server=(localdb)\MSSQLLocalDB;Database=StudentDb;Trusted_Connection=True;TrustServerCertificate=True");
    }
}
