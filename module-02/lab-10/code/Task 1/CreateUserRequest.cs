using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Task1;

// 1. Creating a C# model CreateUserRequest matching the JSON structure.
public class CreateUserRequest
{
    [Required]
    public string FirstName { get; set; } = string.Empty;

    [Required]
    public string LastName { get; set; } = string.Empty;

    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    // Вік необов'язковий. Якщо його не задано, у JSON не буде поля age.
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? Age { get; set; }
}
