using System.Runtime.CompilerServices;
using Collection.Api.Features.Books;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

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

  [HttpGet("{id:Guid}")]
  public async Task<ActionResult<BookDto>> GetById(Guid id)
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

    return CreatedAtAction(nameof(GetById), new { id = bookDto.Id}, bookDto);
  }

  [HttpPut]
  public ActionResult<BookDto> UpdateBook(UpdateBookRequest book)
  {
    throw new NotImplementedException();
  }

  [HttpDelete]
  public async Task<ActionResult> DeleteBook(int id)
  {
    throw new NotImplementedException();
  }
}