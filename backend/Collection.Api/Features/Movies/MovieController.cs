namespace Collection.Api.Features.Movies;

using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class MovieController : ControllerBase
{
  private readonly IMovieService _movieService;

  public MovieController(IMovieService movieService)
  {
    _movieService = movieService;
  }

  [HttpGet]
  public async Task<ActionResult<List<MovieDto>>> GetAllMovies()
  {
    var movies = await _movieService.GetAllMovies();

    return Ok(movies);
  }

  [HttpGet("{id:int}")]
  public async Task<ActionResult<MovieDto>> GetMoviebyId(int id)
  {
    var movie = await _movieService.GetMovieById(id);

    if (movie is null)
      return NotFound();

    return Ok(movie);
  }

  [HttpPost]
  public async Task<ActionResult<MovieDto>> CreateMovie(CreateMovieRequest newMovie)
  {
    var movie = await _movieService.CreateMovie(newMovie);

    return Ok(movie);
  }

  [HttpPut]
  public async Task<ActionResult<MovieDto>> UpdateMovie(
    int id,
    UpdateMovieRequest movieToUpdate
  )
  {
    var movie = await _movieService.UpdateMovie(id, movieToUpdate);

    if (movie is null)
      return NotFound();

    return Ok(movie);
  }

  [HttpDelete]
  public async Task<ActionResult<int>> DeleteMove(int id)
  {
    var movieId = await _movieService.DeleteMovie(id);

    if (movieId is null)
      return NotFound();

    return NoContent();
  }
}
