using Microsoft.EntityFrameworkCore;
using UmlAiGenApi.Models;
using UmlAiGenApi.Services;

namespace UmlAiGenApi;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    public DbSet<TodoList> TodoLists { get; set; } = null!;

    public DbSet<Alarm> Alarms { get; set; } = null!;

    public DbSet<User> Users { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(e =>
        {
            e.HasIndex(u => u.Login).IsUnique();
            e.HasData(new User
            {
                Id = 1,
                Login = "admin",
                Password = UserService.Hash("admin", "todoapp-dev-salt"),
                Role = "Admin"
            });
        });
    }
}