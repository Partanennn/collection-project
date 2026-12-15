public class MetaData
{
  public int ID { get; set; }
  public string Title { get; set; } = string.Empty;
  public MediaFormat Format { get; set; }
  public string? CoverImagePath { get; set; }
  public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
  public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
  public string CreatedBy { get; set; } = string.Empty;
  public string LastUpdatedBy { get; set; } = string.Empty;
}