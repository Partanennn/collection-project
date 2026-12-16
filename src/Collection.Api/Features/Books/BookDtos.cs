using System.ComponentModel.DataAnnotations;

namespace Collection.Api.Features.Books;
public record BookDto(
  int Id,
  string Title,
  string? Author,
  string? Isbn,
  DateTime? PublishedDate,
  string? CoverImagePath,
  MediaFormat? Format,
  DateTime? PurchaseDate
);

public record CreateBookRequest(
  // TODO: More will be added later
  [Required] string Title, 
  string? Author,
  string? Isbn,
  DateTime? PublishedDate,
  string? CoverImagePath,
  MediaFormat? Format,
  DateTime? PurchaseDate
);

public record UpdateBookRequest(
  string Title,
  string? Author,
  string? Isbn,
  DateTime? PublishedDate
);

public record DeleteBookRequest(
  int Id
);