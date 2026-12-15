public record BookDto(
  string Title,
  string? Author,
  string? Isbn,
  DateTime? PublishedDate
);