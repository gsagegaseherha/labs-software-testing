using Microsoft.EntityFrameworkCore;

namespace Task3;

// Репозиторій читає та записує користувачів через контекст EF Core.
public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
}
