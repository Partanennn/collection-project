namespace Collection.Api.Features.Users;

public interface IUserService
{
  Task<List<UserDto>> GetAllUsers();
  Task<UserDto?> GetUserById(int id);
  Task<UserDto> CreateUser(CreateUserRequest newUser);
  Task<UserDto?> UpdateUser(int id, UpdateUserRequest userToUpdate);
  Task<int?> DeleteUser(int id);
}
