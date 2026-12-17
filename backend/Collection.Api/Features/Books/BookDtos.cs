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
  [Required] string Title,
  string? Author,
  string? Isbn,
  DateTime? PublishedDate,
  string? CoverImagePath,
  MediaFormat? Format,
  DateTime? PurchaseDate
);

public record UpdateBookRequest(
  [Required] int Id,
  [Required] string Title,
  string? Author,
  string? Isbn,
  DateTime? PublishedDate,
  string? CoverImagePath,
  MediaFormat? Format,
  DateTime? PurchaseDate
);

public record DeleteBookRequest([Required] int Id);
