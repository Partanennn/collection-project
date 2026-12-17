namespace Collection.Api.Features.Books;

using Microsoft.EntityFrameworkCore;

public class BookService : IBookService
{
  private readonly AppDbContext _db;

  public BookService(AppDbContext db)
  {
    _db = db;
  }

  public async Task<List<BookDto>> GetAllBooks()
  {
    var books = await _db
      .Books.AsNoTracking()
      .OrderBy(b => b.Id)
      .Select(b => new BookDto(
        b.Id,
        b.Title,
        b.Author,
        b.Isbn,
        b.PublishedDate,
        b.CoverImagePath,
        b.Format,
        b.PurchaseDate
      ))
      .ToListAsync();

    return books;
  }

  public async Task<BookDto?> GetBookById(int id)
  {
    var book = await _db.Books.AsNoTracking().FirstOrDefaultAsync(b => b.Id == id);

    if (book is null)
      return null;

    return new BookDto(
      book.Id,
      book.Title,
      book.Author,
      book.Isbn,
      book.PublishedDate,
      book.CoverImagePath,
      book.Format,
      book.PurchaseDate
    );
  }

  public async Task<BookDto> CreateBook(CreateBookRequest newBook)
  {
    var book = new Book
    {
      Title = newBook.Title,
      Author = newBook.Author,
      Isbn = NormalizeIsbn(newBook.Isbn),
      PublishedDate = newBook.PublishedDate,
      CoverImagePath = newBook.CoverImagePath,
      Format = newBook.Format ?? MediaFormat.Hardcover,
      PurchaseDate = newBook.PurchaseDate,
    };

    // TODO: Add book data fetch from 3rd party
    await _db.Books.AddAsync(book);
    await _db.SaveChangesAsync();

    return new BookDto(
      book.Id,
      book.Title,
      book.Author,
      book.Isbn,
      book.PublishedDate,
      book.CoverImagePath,
      book.Format,
      book.PurchaseDate
    );
  }

  public async Task<BookDto?> UpdateBook(int id, UpdateBookRequest book)
  {
    var bookToUpdate = await _db.Books.FindAsync(id);
    if (bookToUpdate is null)
      return null;

    _db.Entry(bookToUpdate).CurrentValues.SetValues(book);
    bookToUpdate.Isbn = NormalizeIsbn(book.Isbn);
    await _db.SaveChangesAsync();

    return new BookDto(
      bookToUpdate.Id,
      bookToUpdate.Title,
      bookToUpdate.Author,
      bookToUpdate.Isbn,
      bookToUpdate.PublishedDate,
      bookToUpdate.CoverImagePath,
      bookToUpdate.Format,
      bookToUpdate.PurchaseDate
    );
  }

  public async Task<int?> DeleteBook(int id)
  {
    var book = await _db.Books.FindAsync(id);
    if (book is null)
      return null;

    _db.Remove(book);
    await _db.SaveChangesAsync();

    return book.Id;
  }

  private static string? NormalizeIsbn(string? isbn)
  {
    if (string.IsNullOrWhiteSpace(isbn))
      return null;

    return new string(isbn.Where(char.IsLetterOrDigit).ToArray()).ToUpperInvariant();
  }
}
