namespace Task3;

// Модель запису, якому база даних призначає Id.
public class User
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required string Email { get; set; }
}
