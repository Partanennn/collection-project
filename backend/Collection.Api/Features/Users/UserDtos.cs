using System.ComponentModel.DataAnnotations;

namespace Collection.Api.Features.Users;

public record UserDto(int Id, string Name, string? Username, Role Role, string? Email);

public record CreateUserRequest(
  [Required] string Name,
  string? Username,
  Role Role,
  string? Email
);

public record UpdateUserRequest(
  [Required] int Id,
  [Required] string Name,
  string? Username,
  Role Role,
  string? Email
);

public record DeleteUserRequest([Required] int Id);

public record AddUserBookRequest(
  [Required] int BookId,
  DateTime? PurchaseDate,
  string? CoverImagePath
);

public record UpdateUserBookRequest(DateTime? PurchaseDate, string? CoverImagePath);

public record AddUserMovieRequest(
  [Required] int MovieId,
  DateTime? PurchaseDate,
  string? CoverImagePath
);

public record UpdateUserMovieRequest(DateTime? PurchaseDate, string? CoverImagePath);
