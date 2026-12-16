namespace Collection.Api.Features.Books;
public interface IBookService 
{
  Task<List<BookDto>> GetAllBooks();
  Task<BookDto?> GetBookById(Guid id);
  Task<BookDto> CreateBook(CreateBookRequest newBook);
  Task<BookDto> UpdateBook(UpdateBookRequest book);
}