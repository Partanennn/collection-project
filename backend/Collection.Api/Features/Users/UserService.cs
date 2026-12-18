using Collection.Api.Features.Books;
using Collection.Api.Features.Movies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;

namespace Collection.Api.Features.Users;

public class UserService : IUserService
{
  private readonly AppDbContext _db;

  public UserService(AppDbContext db)
  {
    _db = db;
  }

  public async Task<List<UserDto>> GetAllUsers()
  {
    var users = await _db
      .Users.AsNoTracking()
      .OrderBy(u => u.Id)
      .Select(u => new UserDto(
        u.Id,
        u.Name,
        u.UserName,
        u.Email,
        _db.UserRoles.Where(ur => ur.UserId == u.Id)
          .Join(_db.Roles, ur => ur.RoleId, r => r.Id, (ur, r) => r.Name!)
          .ToList()
      ))
      .ToListAsync();

    return users;
  }

  [Authorize(Roles = Roles.Admin)]
  public async Task<UserDto?> GetUserById(int id)
  {
    var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == id);

    if (user is null)
      return null;

    return new UserDto(
      user.Id,
      user.Name,
      user.UserName,
      user.Email,
      _db.UserRoles.Where(ur => ur.UserId == user.Id)
        .Join(_db.Roles, ur => ur.RoleId, r => r.Id, (ur, r) => r.Name!)
        .ToList()
    );
  }

  public async Task<UserDto> CreateUser(CreateUserRequest newUser)
  {
    var user = new User
    {
      Name = newUser.Name,
      UserName = newUser.Username,
      Email = newUser.Email,
    };

    await _db.Users.AddAsync(user);
    await _db.SaveChangesAsync();

    return new UserDto(
      user.Id,
      user.Name,
      user.UserName,
      user.Email,
      _db.UserRoles.Where(ur => ur.UserId == user.Id)
        .Join(_db.Roles, ur => ur.RoleId, r => r.Id, (ur, r) => r.Name!)
        .ToList()
    );
  }

  public async Task<UserDto?> UpdateUser(int id, UpdateUserRequest userToUpdate)
  {
    var user = await _db.Users.FindAsync(id);
    if (user is null)
      return null;

    user.Name = userToUpdate.Name;
    user.UserName = userToUpdate.Username;
    user.Email = userToUpdate.Email;
    user.UpdatedAt = DateTime.UtcNow;
    await _db.SaveChangesAsync();

    return new UserDto(
      user.Id,
      user.Name,
      user.UserName,
      user.Email,
      _db.UserRoles.Where(ur => ur.UserId == user.Id)
        .Join(_db.Roles, ur => ur.RoleId, r => r.Id, (ur, r) => r.Name!)
        .ToList()
    );
  }

  public async Task<int?> DeleteUser(int id)
  {
    var user = await _db.Users.FindAsync(id);
    if (user is null)
      return null;

    _db.Remove(user);
    await _db.SaveChangesAsync();

    return user.Id;
  }

  public async Task<List<BookDto>> GetUserBooks(int userId)
  {
    return await _db
      .UserBooks.AsNoTracking()
      .Where(ub => ub.UserId == userId)
      .Select(ub => new BookDto(
        ub.Book.Id,
        ub.Book.Title,
        ub.Book.Author,
        ub.Book.Isbn,
        ub.Book.PublishedDate,
        ub.CoverImagePath ?? ub.Book.CoverImagePath,
        ub.Book.Format,
        ub.PurchaseDate
      ))
      .ToListAsync();
  }

  public async Task<List<MovieDto>> GetUserMovies(int userId)
  {
    return await _db
      .UserMovies.AsNoTracking()
      .Where(um => um.UserId == userId)
      .Select(um => new MovieDto(
        um.Movie.Id,
        um.Movie.Title,
        um.Movie.Director,
        um.Movie.Imdb,
        um.Movie.ReleaseDate,
        um.Movie.Runtime_minutes,
        um.Movie.Tag_line,
        um.CoverImagePath ?? um.Movie.CoverImagePath,
        um.Movie.Format,
        um.PurchaseDate
      ))
      .ToListAsync();
  }

  public async Task<bool> AddBookToUser(
    int userId,
    int bookId,
    DateTime? purchaseDate,
    string? coverImagePath
  )
  {
    if (
      !await _db.Users.AnyAsync(u => u.Id == userId)
      || !await _db.Books.AnyAsync(b => b.Id == bookId)
    )
      return false;

    var existing = await _db.UserBooks.FirstOrDefaultAsync(ub =>
      ub.UserId == userId && ub.BookId == bookId
    );
    if (existing is not null)
    {
      existing.PurchaseDate = purchaseDate;
      existing.CoverImagePath = coverImagePath;
      await _db.SaveChangesAsync();
      return true;
    }

    _db.UserBooks.Add(
      new UserBook
      {
        UserId = userId,
        BookId = bookId,
        PurchaseDate = purchaseDate,
        CoverImagePath = coverImagePath,
      }
    );
    await _db.SaveChangesAsync();
    return true;
  }

  public async Task<bool> UpdateUserBook(
    int userId,
    int bookId,
    DateTime? purchaseDate,
    string? coverImagePath
  )
  {
    var ownership = await _db.UserBooks.FirstOrDefaultAsync(ub =>
      ub.UserId == userId && ub.BookId == bookId
    );
    if (ownership is null)
      return false;

    ownership.PurchaseDate = purchaseDate;
    ownership.CoverImagePath = coverImagePath;
    await _db.SaveChangesAsync();
    return true;
  }

  public async Task<bool> RemoveBookFromUser(int userId, int bookId)
  {
    var ownership = await _db.UserBooks.FirstOrDefaultAsync(ub =>
      ub.UserId == userId && ub.BookId == bookId
    );
    if (ownership is null)
      return false;

    _db.UserBooks.Remove(ownership);
    await _db.SaveChangesAsync();
    return true;
  }

  public async Task<bool> AddMovieToUser(
    int userId,
    int movieId,
    DateTime? purchaseDate,
    string? coverImagePath
  )
  {
    if (
      !await _db.Users.AnyAsync(u => u.Id == userId)
      || !await _db.Movies.AnyAsync(m => m.Id == movieId)
    )
      return false;

    var existing = await _db.UserMovies.FirstOrDefaultAsync(um =>
      um.UserId == userId && um.MovieId == movieId
    );
    if (existing is not null)
    {
      existing.PurchaseDate = purchaseDate;
      existing.CoverImagePath = coverImagePath;
      await _db.SaveChangesAsync();
      return true;
    }

    _db.UserMovies.Add(
      new UserMovie
      {
        UserId = userId,
        MovieId = movieId,
        PurchaseDate = purchaseDate,
        CoverImagePath = coverImagePath,
      }
    );
    await _db.SaveChangesAsync();
    return true;
  }

  public async Task<bool> UpdateUserMovie(
    int userId,
    int movieId,
    DateTime? purchaseDate,
    string? coverImagePath
  )
  {
    var ownership = await _db.UserMovies.FirstOrDefaultAsync(um =>
      um.UserId == userId && um.MovieId == movieId
    );
    if (ownership is null)
      return false;

    ownership.PurchaseDate = purchaseDate;
    ownership.CoverImagePath = coverImagePath;
    await _db.SaveChangesAsync();
    return true;
  }

  public async Task<bool> RemoveMovieFromUser(int userId, int movieId)
  {
    var ownership = await _db.UserMovies.FirstOrDefaultAsync(um =>
      um.UserId == userId && um.MovieId == movieId
    );
    if (ownership is null)
      return false;

    _db.UserMovies.Remove(ownership);
    await _db.SaveChangesAsync();
    return true;
  }
}
