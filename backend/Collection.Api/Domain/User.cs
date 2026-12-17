using System.ComponentModel.DataAnnotations;

public class User : MetaData
{
  [Required]
  public string Name { get; set; } = string.Empty;

  public string? Username { get; set; }

  public Role Role { get; set; } = Role.User;
  public string? Email { get; set; } = string.Empty;

  public ICollection<UserBook> UserBooks { get; set; } = new List<UserBook>();
  public ICollection<UserMovie> UserMovies { get; set; } = new List<UserMovie>();
}
