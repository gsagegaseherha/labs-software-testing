using Microsoft.EntityFrameworkCore;

namespace Task2;

// 1. Create an AppDbContext using Entity Framework Core and a table Users.
public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
}
