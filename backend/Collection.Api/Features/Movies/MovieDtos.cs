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

public record UpdateMovieRequest(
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

public record DeleteMovie(int Id);
