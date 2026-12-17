namespace Collection.Api.Features.Users;

public interface IUserService
{
  Task<List<UserDto>> GetAllUsers();
  Task<UserDto?> GetUserById(int id);
  Task<UserDto> CreateUser(CreateUserRequest newUser);
  Task<UserDto?> UpdateUser(int id, UpdateUserRequest userToUpdate);
  Task<int?> DeleteUser(int id);
  Task<List<Books.BookDto>> GetUserBooks(int userId);
  Task<List<Movies.MovieDto>> GetUserMovies(int userId);
  Task<bool> AddBookToUser(int userId, int bookId, DateTime? purchaseDate, string? coverImagePath);
  Task<bool> UpdateUserBook(int userId, int bookId, DateTime? purchaseDate, string? coverImagePath);
  Task<bool> RemoveBookFromUser(int userId, int bookId);
  Task<bool> AddMovieToUser(int userId, int movieId, DateTime? purchaseDate, string? coverImagePath);
  Task<bool> UpdateUserMovie(int userId, int movieId, DateTime? purchaseDate, string? coverImagePath);
  Task<bool> RemoveMovieFromUser(int userId, int movieId);
}
