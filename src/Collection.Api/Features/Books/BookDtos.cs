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
  string Title,
  string? Author,
  string? Isbn,
  DateTime? PublishedDate,
  string? CoverImagePath,
  MediaFormat? Format,
  DateTime? PurchaseDate
);

public record UpdateBookRequest(
  int Id,
  string Title,
  string? Author,
  string? Isbn,
  DateTime? PublishedDate,
  string? CoverImagePath,
  MediaFormat? Format,
  DateTime? PurchaseDate
);

public record DeleteBookRequest(
  int Id
);