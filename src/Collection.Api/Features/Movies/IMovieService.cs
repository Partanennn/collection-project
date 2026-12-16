namespace Collection.Api.Features.Movies;

public interface IMovieService
{
  Task<List<MovieDto>> GetAllMovies();
  Task<MovieDto?> GetMovieById(int id);
  Task<MovieDto> CreateMovie(CreateMovieRequest movie);
  Task<MovieDto?> UpdateMovie(int id, UpdateMovieRequest movie);
  Task<int?> DeleteMovie(int id);
}
