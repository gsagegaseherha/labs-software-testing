using System.ComponentModel.DataAnnotations;

namespace Task3;

// Вхідні дані POST /api/users. Клієнт передає лише ім'я та електронну адресу.
public class CreateUserRequest
{
    [Required]
    public string Name { get; init; } = string.Empty;

    [Required, EmailAddress]
    public string Email { get; init; } = string.Empty;
}
