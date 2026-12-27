using Microsoft.EntityFrameworkCore;

namespace Task2;

// 2. Implement a UserRepository.
public class UserRepository(AppDbContext db)
{
    // 2a. AddUserAsync(User user)
    public async Task AddUserAsync(User user)
    {
        db.Users.Add(user);
        await db.SaveChangesAsync();
    }

    // 2b. GetUserByIdAsync(int id)
    public Task<User?> GetUserByIdAsync(int id)
    {
        return db.Users.AsNoTracking().SingleOrDefaultAsync(user => user.Id == id);
    }

    // 3c. Negative inputs
    public async Task DeleteUserAsync(int id)
    {
        var user = await db.Users.FindAsync(id);
        if (user is not null)
        {
            db.Users.Remove(user);
            await db.SaveChangesAsync();
        }
    }
}
