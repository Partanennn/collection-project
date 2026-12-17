using System.ComponentModel.DataAnnotations;

namespace Collection.Api.Features.Movies;

public record MovieDto(
  int Id,
  string Title,
  string? Director,
  string? Imdb,
  DateTime? ReleaseDate,
  int? Runtime_minutes,
  string? Tag_line,
  string? CoverImagePath,
  MediaFormat? Format,
  DateTime? PurchaseDate
);

public record CreateMovieRequest(
  [Required] string Title,
  string? Director,
  string? Imdb,
  DateTime? ReleaseDate,
  int? Runtime_minutes,
  string? Tag_line,
  string? CoverImagePath,
  MediaFormat? Format,
  DateTime? PurchaseDate
);

public record UpdateMovieRequest(
  [Required] int Id,
  [Required] string Title,
  string? Director,
  string? Imdb,
  DateTime? ReleaseDate,
  int? Runtime_minutes,
  string? Tag_line,
  string? CoverImagePath,
  MediaFormat? Format,
  DateTime? PurchaseDate
);

public record DeleteMovieRequest([Required] int Id);
