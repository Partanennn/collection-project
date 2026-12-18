namespace Collection.Api.Features.Books;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class BookController : ControllerBase
{
  private readonly IBookService _bookService;

  public BookController(IBookService bookService)
  {
    _bookService = bookService;
  }

  [HttpGet]
  [Authorize(Roles = "Admin")]
  public async Task<ActionResult<List<BookDto>>> GetAllBooks()
  {
    var books = await _bookService.GetAllBooks();

    return Ok(books);
  }

  [HttpGet("{id:int}")]
  public async Task<ActionResult<BookDto>> GetById(int id)
  {
    var bookDto = await _bookService.GetBookById(id);
    if (bookDto is null)
      return NotFound();

    return Ok(bookDto);
  }

  [HttpPost]
  public async Task<ActionResult<BookDto>> CreateBook(CreateBookRequest newBook)
  {
    var bookDto = await _bookService.CreateBook(newBook);

    return CreatedAtAction(nameof(GetById), new { id = bookDto.Id }, bookDto);
  }

  [HttpPut]
  public async Task<ActionResult<BookDto>> UpdateBook(UpdateBookRequest book)
  {
    var bookDto = await _bookService.UpdateBook(book.Id, book);
    if (bookDto is null)
      return NotFound();

    return Ok(bookDto);
  }

  [HttpDelete]
  public async Task<ActionResult> DeleteBook(DeleteBookRequest request)
  {
    var bookId = await _bookService.DeleteBook(request.Id);
    if (bookId is null)
      return NotFound();

    return NoContent();
  }
}
