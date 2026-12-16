
using Collection.Api.Features.Books;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

public class BooksService : IBookService
{
  private readonly AppDbContext _db;
  
  public BooksService(AppDbContext db) { _db = db; }

  public async Task<List<BookDto>> GetAllBooks()
  {
    var books = await _db.Books.AsNoTracking().Select(b => new BookDto(b.Id, b.Title, b.Author, b.Isbn, b.PublishedDate, b.CoverImagePath, b.Format, b.PurchaseDate)).ToListAsync();
    
    return books;
  }

  public async Task<BookDto?> GetBookById(Guid id)
  {
    var book = await _db.Books.AsNoTracking().FirstOrDefaultAsync(b => b.Id == id);
    
    if (book is null) return null;

    return new BookDto(book.Id, book.Title, book.Author, book.Isbn, book.PublishedDate, book.CoverImagePath, book.Format, book.PurchaseDate);
  }

  public async Task<BookDto> CreateBook(CreateBookRequest newBook)
  {
    var book = new Book
    {
      Title = newBook.Title,
      Author = newBook.Author
    };

    // TODO: Add book data fetch from 3rd party
    _db.Books.Add(book);
    await _db.SaveChangesAsync();

    var dto = new BookDto(book.Id, book.Title, book.Author, book.Isbn, book.PublishedDate, book.CoverImagePath, book.Format, book.PurchaseDate);
    return dto;
  }

    public Task<BookDto> UpdateBook(UpdateBookRequest book)
  {
    throw new NotImplementedException();
  }
}