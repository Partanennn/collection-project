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
    var movieDto = await _movieService.GetMovieById(id);

    if (movieDto is null)
      return NotFound();

    return Ok(movieDto);
  }

  [HttpPost]
  public async Task<ActionResult<MovieDto>> CreateMovie(CreateMovieRequest newMovie)
  {
    var movieDto = await _movieService.CreateMovie(newMovie);

    return Ok(movieDto);
  }

  [HttpPut]
  public async Task<ActionResult<MovieDto>> UpdateMovie(UpdateMovieRequest movieToUpdate)
  {
    var movieDto = await _movieService.UpdateMovie(movieToUpdate.Id, movieToUpdate);

    if (movieDto is null)
      return NotFound();

    return Ok(movieDto);
  }

  [HttpDelete]
  public async Task<ActionResult<int>> DeleteMove(DeleteMovieRequest request)
  {
    var movieId = await _movieService.DeleteMovie(request.Id);

    if (movieId is null)
      return NotFound();

    return NoContent();
  }
}
