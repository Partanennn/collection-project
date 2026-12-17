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
