using System.ComponentModel.DataAnnotations;

public class Book : MetaData
{
  [Required]
  public string Title { get; set; } = string.Empty;

  public string? Author { get; set; }

  public string? Isbn { get; set; }

  public DateTime? PublishedDate { get; set; }

  public string? CoverImagePath { get; set; }

  [Required]
  public MediaFormat Format { get; set; } = MediaFormat.Hardcover;

  public DateTime? PurchaseDate { get; set; }

  public ICollection<UserBook> UserBooks { get; set; } = new List<UserBook>();
}
