namespace Task2;

// Один об'єкт User відповідає одному запису в таблиці Users.
public class User
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required string Email { get; set; }
}
