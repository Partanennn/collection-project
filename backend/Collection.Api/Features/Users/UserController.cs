using Microsoft.AspNetCore.Mvc;

namespace Collection.Api.Features.Users;

[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase
{
  private readonly IUserService _userService;

  public UserController(IUserService userService)
  {
    _userService = userService;
  }

  [HttpGet]
  public async Task<ActionResult<List<UserDto>>> GetAllUsers()
  {
    var users = await _userService.GetAllUsers();

    return Ok(users);
  }

  [HttpGet("{id:int}")]
  public async Task<ActionResult<UserDto>> GetUserById(int id)
  {
    var userDto = await _userService.GetUserById(id);
    if (userDto is null)
      return NotFound();

    return Ok(userDto);
  }

  [HttpPost]
  public async Task<ActionResult<UserDto>> CreateUser(CreateUserRequest newUser)
  {
    var userDto = await _userService.CreateUser(newUser);

    return CreatedAtAction(nameof(GetUserById), new { id = userDto.Id }, userDto);
  }

  [HttpPut]
  public async Task<ActionResult<UserDto>> UpdateUser(
    int id,
    UpdateUserRequest userToUpdate
  )
  {
    var userDto = await _userService.UpdateUser(id, userToUpdate);
    if (userDto is null)
      return NotFound();

    return Ok(userDto);
  }

  [HttpDelete]
  public async Task<ActionResult<int>> DeleteUser(DeleteUserRequest request)
  {
    var userId = await _userService.DeleteUser(request.Id);
    if (userId is null)
      return NotFound();

    return NoContent();
  }
}
