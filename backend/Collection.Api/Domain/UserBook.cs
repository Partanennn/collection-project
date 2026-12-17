public class UserBook
{
  public int UserId { get; set; }
  public User User { get; set; } = null!;

  public int BookId { get; set; }
  public Book Book { get; set; } = null!;

  public DateTime? PurchaseDate { get; set; }
  public string? CoverImagePath { get; set; }
  public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
