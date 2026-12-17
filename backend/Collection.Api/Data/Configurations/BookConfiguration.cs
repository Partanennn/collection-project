using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public sealed class BookConfiguration : IEntityTypeConfiguration<Book>
{
  public void Configure(EntityTypeBuilder<Book> builder)
  {
    builder.Property(b => b.Isbn).HasMaxLength(30);

    builder
      .HasIndex(b => new { b.Isbn, b.Format })
      .IsUnique()
      .HasFilter("\"Isbn\" IS NOT NULL AND \"Isbn\" <> ''");
  }
}
