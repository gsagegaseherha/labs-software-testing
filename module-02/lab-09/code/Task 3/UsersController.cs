using Microsoft.AspNetCore.Mvc;

namespace Task3;

// 1a. UsersController → UserService → UserRepository.
[ApiController]
[Route("api/users")]
public class UsersController(UserService service) : ControllerBase
{
    // 2a. POST /api/users — створюємо користувача і повертаємо його разом з Id.
    [HttpPost]
    public async Task<ActionResult<User>> Create(CreateUserRequest request)
    {
        var user = await service.CreateUserAsync(request);
        return StatusCode(StatusCodes.Status201Created, user);
    }

    // 2b. GET /api/users — повертаємо список збережених користувачів.
    [HttpGet]
    public async Task<ActionResult<List<User>>> GetAll()
    {
        return Ok(await service.GetUsersAsync());
    }
}
