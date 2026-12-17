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

  public async Task<MovieDto> CreateMovie(CreateMovieRequest newMovie)
  {
    var movie = new Movie
    {
      Title = newMovie.Title,
      Director = newMovie.Director,
      Imdb = newMovie.Imdb,
      ReleaseDate = newMovie.ReleaseDate,
      Runtime_minutes = newMovie.Runtime_minutes ?? 0,
      Tag_line = newMovie.Tag_line,
      CoverImagePath = newMovie.CoverImagePath,
      Format = newMovie.Format ?? MediaFormat.Dvd,
      PurchaseDate = newMovie.PurchaseDate,
    };

    await _db.AddAsync(movie);
    await _db.SaveChangesAsync();

    var dto = new MovieDto(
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

    return dto;
  }

  public async Task<MovieDto?> UpdateMovie(int id, UpdateMovieRequest movie)
  {
    var movieToUpdate = await _db.Movies.FindAsync(id);
    if (movieToUpdate is null)
      return null;

    _db.Entry(movieToUpdate).CurrentValues.SetValues(movie);
    await _db.SaveChangesAsync();

    return new MovieDto(
      movieToUpdate.Id,
      movieToUpdate.Title,
      movieToUpdate.Director,
      movieToUpdate.Imdb,
      movieToUpdate.ReleaseDate,
      movieToUpdate.Runtime_minutes,
      movieToUpdate.Tag_line,
      movieToUpdate.CoverImagePath,
      movieToUpdate.Format,
      movieToUpdate.PurchaseDate
    );
  }

  public async Task<int?> DeleteMovie(int id)
  {
    var movie = await _db.Movies.FindAsync(id);
    if (movie is null)
      return null;

    _db.Remove(movie);
    await _db.SaveChangesAsync();

    return movie.Id;
  }
}
