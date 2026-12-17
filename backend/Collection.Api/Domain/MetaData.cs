public class MetaData
{
  public int Id { get; set; }
  public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
  public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
  public string CreatedBy { get; set; } = string.Empty;
  public string LastUpdatedBy { get; set; } = string.Empty;
}
