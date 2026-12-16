namespace Collection.Api.Features.Movies;

using Microsoft.AspNetCore.Mvc;

public class MovieController : ControllerBase
{
  private readonly IMovieService _movieService;

  public MovieController(IMovieService movieService)
  {
    _movieService = movieService;
  }
}
