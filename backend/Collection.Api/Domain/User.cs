using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

public class User : IdentityUser<int>
{
  [Required]
  public string Name { get; set; } = string.Empty;

  public Role Role { get; set; } = Role.User;

  public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
  public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
  public string CreatedBy { get; set; } = string.Empty;
  public string LastUpdatedBy { get; set; } = string.Empty;

  public ICollection<UserBook> UserBooks { get; set; } = new List<UserBook>();
  public ICollection<UserMovie> UserMovies { get; set; } = new List<UserMovie>();
}
