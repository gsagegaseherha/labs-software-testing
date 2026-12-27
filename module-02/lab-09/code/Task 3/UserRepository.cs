using Microsoft.EntityFrameworkCore;

namespace Task3;

// UserRepository — виконує запити до таблиці Users.
public class UserRepository(AppDbContext db)
{
    public async Task AddUserAsync(User user)
    {
        db.Users.Add(user);
        await db.SaveChangesAsync();
    }

    public Task<List<User>> GetUsersAsync()
    {
        return db.Users.AsNoTracking().OrderBy(user => user.Id).ToListAsync();
    }
}
