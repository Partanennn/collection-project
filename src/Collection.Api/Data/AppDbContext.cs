using Microsoft.EntityFrameworkCore;

public class AppDbContext : DbContext
{
  public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

  public DbSet<Book> Books => Set<Book>();
  public DbSet<Movie> Movies => Set<Movie>();

  protected override void OnModelCreating(ModelBuilder modelBuilder)
  {
    // Finds IEntityTypeConfituration<T> classes from Data/Configurations
    modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
  }
}