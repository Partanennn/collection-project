using System.Runtime.CompilerServices;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/[controller]")]
public class BooksController : ControllerBase
{
  private readonly AppDbContext _db;

  public BooksController(AppDbContext db) => _db = db;

  [HttpPost]
  public async Task<ActionResult<BookDto>> CreateBook(CreateBook newBook)
  {
    var book = new Book
    {
      Title = newBook.Title,
      Author = newBook.Author
    };

    // TODO: Add book data fetch from 3rd party
    _db.Books.Add(book);
    await _db.SaveChangesAsync();

    var dto = new BookDto(book.Title, book.Author, book.Isbn,
      book.PublishedDate, book.CoverImagePath, book.Format, book.PurchaseDate);
    return CreatedAtAction(nameof(GetById), new { id = book.Id }, dto);
  }

  [HttpGet("{id:Guid}")]
  public async Task<ActionResult<BookDto>> GetById(Guid id)
  {
    var book = await _db.Books.AsNoTracking().FirstOrDefaultAsync(b => b.Id == id);
    if (book is null)
    {
      return Ok();
    }
    return new BookDto(book.Title, book.Author, book.Isbn, book.PublishedDate, book.CoverImagePath, book.Format, book.PurchaseDate);
  }

  [HttpPost]
  public ActionResult<BookDto> UpdateBook(UpdateBook book)
  {
    throw new NotImplementedException();
  }

  [HttpDelete]
  public async Task<ActionResult> DeleteBook(int id)
  {
    var book = await _db.Books.FindAsync(id);
    if (book is null) return NotFound();

    _db.Books.Remove(book);
    await _db.SaveChangesAsync();
    return NoContent();
  }
}