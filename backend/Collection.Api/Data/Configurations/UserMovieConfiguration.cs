using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public sealed class UserMovieConfiguration : IEntityTypeConfiguration<UserMovie>
{
  public void Configure(EntityTypeBuilder<UserMovie> builder)
  {
    builder.HasKey(um => new { um.UserId, um.MovieId });

    builder
      .HasOne(um => um.User)
      .WithMany(u => u.UserMovies)
      .HasForeignKey(um => um.UserId)
      .OnDelete(DeleteBehavior.Cascade);

    builder
      .HasOne(um => um.Movie)
      .WithMany(m => m.UserMovies)
      .HasForeignKey(um => um.MovieId)
      .OnDelete(DeleteBehavior.Cascade);
  }
}
