using Microsoft.EntityFrameworkCore;

namespace Collection.Api.Features.Movies;

public class MovieService : IMovieService
{
  private readonly AppDbContext _db;

  public MovieService(AppDbContext db)
  {
    _db = db;
  }

  public async Task<List<MovieDto>> GetAllMovies()
  {
    var movies = await _db
      .Movies.AsNoTracking()
      .Select(m => new MovieDto(
        m.Id,
        m.Title,
        m.Director,
        m.Imdb,
        m.ReleaseDate,
        m.Runtime_minutes,
        m.Tag_line,
        m.CoverImagePath,
        m.Format,
        m.PurchaseDate
      ))
      .ToListAsync();

    return movies;
  }

  public async Task<MovieDto?> GetMovieById(int id)
  {
    var movie = await _db.Movies.AsNoTracking().FirstOrDefaultAsync(m => m.Id == id);

    if (movie is null)
      return null;

    return new MovieDto(
      movie.Id,
      movie.Title,
      movie.Director,
      movie.Imdb,
      movie.ReleaseDate,
      movie.Runtime_minutes,
      movie.Tag_line,
      movie.CoverImagePath,
      movie.Format,
      movie.PurchaseDate
    );
  }

  public Task<MovieDto> CreateMovie(CreateMovieRequest movie)
  {
    throw new NotImplementedException();
  }

  public Task<int?> DeleteMovie(int id)
  {
    throw new NotImplementedException();
  }

  public Task<MovieDto?> UpdateMovie(int id, UpdateMovieRequest movie)
  {
    throw new NotImplementedException();
  }
}
