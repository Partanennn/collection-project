using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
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
      .Select(u => new UserDto(u.Id, u.Name, u.Username, u.Role, u.Email))
      .ToListAsync();

    return users;
  }

  public async Task<UserDto?> GetUserById(int id)
  {
    var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == id);

    if (user is null)
      return null;

    return new UserDto(user.Id, user.Name, user.Username, user.Role, user.Email);
  }

  public async Task<UserDto> CreateUser(CreateUserRequest newUser)
  {
    var user = new User
    {
      Name = newUser.Name,
      Username = newUser.Username,
      Role = newUser.Role,
      Email = newUser.Email,
    };

    await _db.Users.AddAsync(user);
    await _db.SaveChangesAsync();

    return new UserDto(user.Id, user.Name, user.Username, user.Role, user.Email);
  }

  public async Task<UserDto?> UpdateUser(int id, UpdateUserRequest userToUpdate)
  {
    var user = await _db.Users.FindAsync(id);
    if (user is null)
      return null;

    _db.Users.Entry(user).CurrentValues.SetValues(userToUpdate);
    await _db.SaveChangesAsync();

    return new UserDto(user.Id, user.Name, user.Username, user.Role, user.Email);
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
}
