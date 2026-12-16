namespace Collection.Api.Features.Books;

public interface IBookService
{
  Task<List<BookDto>> GetAllBooks();
  Task<BookDto?> GetBookById(int id);
  Task<BookDto> CreateBook(CreateBookRequest newBook);
  Task<BookDto?> UpdateBook(int id, UpdateBookRequest book);
  Task<int?> DeleteBook(int id);
}
