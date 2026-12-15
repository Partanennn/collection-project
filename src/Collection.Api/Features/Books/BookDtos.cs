public record BookDto(
  string Title,
  string? Author,
  string? Isbn,
  DateTime? PublishedDate,
  string? CoverImagePath,
  MediaFormat? Format,
  DateTime? PurchaseDate
);

public record CreateBook(
  // More will be added later
  string Title, string? Author
);

public record UpdateBook(
  string Title,
  string? Author,
  string? Isbn,
  DateTime? PublishedDate
);