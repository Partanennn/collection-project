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

  [HttpGet("{id:int}/books")]
  public async Task<ActionResult<List<Books.BookDto>>> GetUserBooks(int id)
  {
    if (await _userService.GetUserById(id) is null)
      return NotFound();

    return Ok(await _userService.GetUserBooks(id));
  }

  [HttpPost("{id:int}/books")]
  public async Task<IActionResult> AddBook(int id, AddUserBookRequest request)
  {
    if (
      !await _userService.AddBookToUser(
        id,
        request.BookId,
        request.PurchaseDate,
        request.CoverImagePath
      )
    )
      return NotFound();

    return NoContent();
  }

  [HttpPut("{id:int}/books/{bookId:int}")]
  public async Task<IActionResult> UpdateBook(
    int id,
    int bookId,
    UpdateUserBookRequest request
  )
  {
    if (
      !await _userService.UpdateUserBook(
        id,
        bookId,
        request.PurchaseDate,
        request.CoverImagePath
      )
    )
      return NotFound();

    return NoContent();
  }

  [HttpDelete("{id:int}/books/{bookId:int}")]
  public async Task<IActionResult> RemoveBook(int id, int bookId)
  {
    if (!await _userService.RemoveBookFromUser(id, bookId))
      return NotFound();

    return NoContent();
  }

  [HttpGet("{id:int}/movies")]
  public async Task<ActionResult<List<Movies.MovieDto>>> GetUserMovies(int id)
  {
    if (await _userService.GetUserById(id) is null)
      return NotFound();

    return Ok(await _userService.GetUserMovies(id));
  }

  [HttpPost("{id:int}/movies")]
  public async Task<IActionResult> AddMovie(int id, AddUserMovieRequest request)
  {
    if (
      !await _userService.AddMovieToUser(
        id,
        request.MovieId,
        request.PurchaseDate,
        request.CoverImagePath
      )
    )
      return NotFound();

    return NoContent();
  }

  [HttpPut("{id:int}/movies/{movieId:int}")]
  public async Task<IActionResult> UpdateMovie(
    int id,
    int movieId,
    UpdateUserMovieRequest request
  )
  {
    if (
      !await _userService.UpdateUserMovie(
        id,
        movieId,
        request.PurchaseDate,
        request.CoverImagePath
      )
    )
      return NotFound();

    return NoContent();
  }

  [HttpDelete("{id:int}/movies/{movieId:int}")]
  public async Task<IActionResult> RemoveMovie(int id, int movieId)
  {
    if (!await _userService.RemoveMovieFromUser(id, movieId))
      return NotFound();

    return NoContent();
  }
}
