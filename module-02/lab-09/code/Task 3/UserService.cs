namespace Task3;

// UserService — готує дані з контролера та передає їх у UserRepository.
public class UserService(UserRepository repository)
{
    public async Task<User> CreateUserAsync(CreateUserRequest request)
    {
        var user = new User
        {
            Name = request.Name.Trim(),
            Email = request.Email.Trim()
        };

        await repository.AddUserAsync(user);
        return user;
    }

    public Task<List<User>> GetUsersAsync()
    {
        return repository.GetUsersAsync();
    }
}
