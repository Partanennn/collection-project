using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class BooksController : ControllerBase
{
  public BooksController() { }

  [HttpGet]
  public ActionResult<List<BookDto>> GetBook()
  {
    return Ok(new List<BookDto>
    {
      new(
        "The Hobbit",
        "J.R.R. Tolkien",
        "9780547928227",
        new DateTime(1937, 9, 21))
    });
  }

  [HttpPost]
  public ActionResult<BookDto> AddBook()
  {
    return Ok(
      new BookDto(
        "The Hobbit",
        "J.R.R. Tolkien",
        "9780547928227",
        new DateTime(1937, 9, 21)
      ));
  }
}