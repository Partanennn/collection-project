using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

public class AppDbContext
  : IdentityDbContext<User, IdentityRole<int>, int>
{
  public AppDbContext(DbContextOptions<AppDbContext> options)
    : base(options) { }

  public DbSet<Book> Books => Set<Book>();
  public DbSet<Movie> Movies => Set<Movie>();
  public DbSet<UserBook> UserBooks => Set<UserBook>();
  public DbSet<UserMovie> UserMovies => Set<UserMovie>();

  protected override void OnModelCreating(ModelBuilder modelBuilder)
  {
    base.OnModelCreating(modelBuilder);
    // Finds IEntityTypeConfituration<T> classes from Data/Configurations
    modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
  }
}
