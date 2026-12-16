namespace Collection.Api.Features.Books;

using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class BooksController : ControllerBase
{
  private readonly IBookService _bookService;
  public BooksController(IBookService bookService) { _bookService = bookService; }

  [HttpGet]
  public async Task<ActionResult<List<BookDto>>> GetAllBooks()
  {
    var books = await _bookService.GetAllBooks();

    return Ok(books);
  }

  [HttpGet("{id:int}")]
  public async Task<ActionResult<BookDto>> GetById(int id)
  {
    var book = await _bookService.GetBookById(id);
    if (book is null) return NotFound();

    return Ok(book);
  }

  [HttpPost]
  public async Task<ActionResult<BookDto>> CreateBook(CreateBookRequest newBook)
  {
    var bookDto = await _bookService.CreateBook(newBook);
    if (bookDto is null) return NotFound();

    return CreatedAtAction(nameof(GetById), new { id = bookDto.Id }, bookDto);
  }

  [HttpPut]
  public async Task<ActionResult<BookDto>> UpdateBook(UpdateBookRequest book)
  {
    var updatedBook = await _bookService.UpdateBook(book, book.Id);
    if (updatedBook is null) return NotFound();

    return Ok(updatedBook);
  }

  [HttpDelete("{id:int}")]
  public async Task<ActionResult> DeleteBook(int id)
  {
    var bookId = await _bookService.DeleteBook(id);
    if (bookId is null) return NotFound();

    return NoContent();
  }
}