using System.ComponentModel.DataAnnotations;

public class Movie : MetaData
{
  [Required]
  public string Title { get; set; } = string.Empty;

  public string? Director { get; set; }

  public string? Imdb { get; set; }

  public DateTime? ReleaseDate { get; set; }

  public int Runtime_minutes { get; set; }

  public string? Tag_line { get; set; } = string.Empty;

  public string? CoverImagePath { get; set; }

  [Required]
  public MediaFormat Format { get; set; } = MediaFormat.Dvd;

  public DateTime? PurchaseDate { get; set; }

  public ICollection<UserMovie> UserMovies { get; set; } = new List<UserMovie>();
}
