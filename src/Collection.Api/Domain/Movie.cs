public class Movie : MetaData
{
  public string? Director { get; set; }
  public string? Imdb { get; set; } = string.Empty;
  public DateTime? ReleaseDate { get; set; }
  public int Runtime_minutes { get; set; }
  public string? Tag_line { get; set; } = string.Empty;
}