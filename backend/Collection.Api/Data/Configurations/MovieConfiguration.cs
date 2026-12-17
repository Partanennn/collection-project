using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public sealed class MovieConfiguration : IEntityTypeConfiguration<Movie>
{
  public void Configure(EntityTypeBuilder<Movie> builder)
  {
    builder.Property(m => m.Imdb).HasMaxLength(20);

    builder
      .HasIndex(m => new { m.Imdb, m.Format })
      .IsUnique()
      .HasFilter("\"Imdb\" IS NOT NULL AND \"Imdb\" <> ''");
  }
}
