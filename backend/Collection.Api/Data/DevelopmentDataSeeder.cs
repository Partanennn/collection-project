using System.Reflection.Metadata;
using Microsoft.EntityFrameworkCore;

public static class DevelopmentDataSeeder
{
  public static async Task SeedDevelopmentDataAsync(AppDbContext db)
  {
    var demoAleksi = await db.Users.FirstOrDefaultAsync(u => u.UserName == "demo-aleksi");
    if (demoAleksi is null)
    {
      demoAleksi = new User
      {
        Name = "Demo Aleksi",
        UserName = "demo-aleksi",
        Email = "aleksi@example.com",
      };
      db.Users.Add(demoAleksi);
    }

    var demoReader = await db.Users.FirstOrDefaultAsync(u => u.UserName == "demo-reader");
    if (demoReader is null)
    {
      demoReader = new User
      {
        Name = "Demo Reader",
        UserName = "demo-reader",
        Email = "reader@example.com",
      };
      db.Users.Add(demoReader);
    }

    await db.SaveChangesAsync();

    var cleanCodeHardcover = await db.Books.FirstOrDefaultAsync(b =>
      b.Isbn == "9780132350884" && b.Format == MediaFormat.Hardcover
    );
    if (cleanCodeHardcover is null)
    {
      cleanCodeHardcover = new Book
      {
        Title = "Clean Code",
        Author = "Robert C. Martin",
        Isbn = "9780132350884",
        PublishedDate = new DateTime(2008, 8, 1, 0, 0, 0, DateTimeKind.Utc),
        Format = MediaFormat.Hardcover,
      };
      db.Books.Add(cleanCodeHardcover);
    }

    var cleanCodeEbook = await db.Books.FirstOrDefaultAsync(b =>
      b.Isbn == "9780132350884" && b.Format == MediaFormat.Ebook
    );
    if (cleanCodeEbook is null)
    {
      cleanCodeEbook = new Book
      {
        Title = "Clean Code",
        Author = "Robert C. Martin",
        Isbn = "9780132350884",
        PublishedDate = new DateTime(2008, 8, 1, 0, 0, 0, DateTimeKind.Utc),
        Format = MediaFormat.Ebook,
      };
      db.Books.Add(cleanCodeEbook);
    }

    var pragmaticProgrammer = await db.Books.FirstOrDefaultAsync(b =>
      b.Isbn == "9780135957059" && b.Format == MediaFormat.Paperback
    );
    if (pragmaticProgrammer is null)
    {
      pragmaticProgrammer = new Book
      {
        Title = "The Pragmatic Programmer",
        Author = "David Thomas and Andrew Hunt",
        Isbn = "9780135957059",
        PublishedDate = new DateTime(2019, 9, 13, 0, 0, 0, DateTimeKind.Utc),
        Format = MediaFormat.Paperback,
      };
      db.Books.Add(pragmaticProgrammer);
    }

    var movies = new[]
    {
      new Movie
      {
        Title = "The Matrix",
        Director = "Lana Wachowski and Lilly Wachowski",
        Imdb = "TT0133093",
        ReleaseDate = new DateTime(1999, 3, 31, 0, 0, 0, DateTimeKind.Utc),
        Runtime_minutes = 136,
        Format = MediaFormat.BluRay,
      },
      new Movie
      {
        Title = "The Matrix",
        Director = "Lana Wachowski and Lilly Wachowski",
        Imdb = "TT0133093",
        ReleaseDate = new DateTime(1999, 3, 31, 0, 0, 0, DateTimeKind.Utc),
        Runtime_minutes = 136,
        Format = MediaFormat.Digital,
      },
      new Movie
      {
        Title = "Harry Potter and the Philosopher's Stone",
        Director = "Chris Columbus",
        Imdb = "TT0241527",
        ReleaseDate = new DateTime(2001, 11, 16, 0, 0, 0, DateTimeKind.Utc),
        Runtime_minutes = 152,
        Format = MediaFormat.BluRay,
      },
      new Movie
      {
        Title = "Harry Potter and the Chamber of Secrets",
        Director = "Chris Columbus",
        Imdb = "TT0295297",
        ReleaseDate = new DateTime(2002, 11, 15, 0, 0, 0, DateTimeKind.Utc),
        Runtime_minutes = 161,
        Format = MediaFormat.BluRay,
      },
      new Movie
      {
        Title = "Harry Potter and the Prisoner of Azkaban",
        Director = "Alfonso Cuarón",
        Imdb = "TT0304141",
        ReleaseDate = new DateTime(2004, 6, 4, 0, 0, 0, DateTimeKind.Utc),
        Runtime_minutes = 142,
        Format = MediaFormat.BluRay,
      },
      new Movie
      {
        Title = "Harry Potter and the Goblet of Fire",
        Director = "Mike Newell",
        Imdb = "TT0330373",
        ReleaseDate = new DateTime(2005, 11, 18, 0, 0, 0, DateTimeKind.Utc),
        Runtime_minutes = 157,
        Format = MediaFormat.BluRay,
      },
      new Movie
      {
        Title = "Harry Potter and the Order of the Phoenix",
        Director = "David Yates",
        Imdb = "TT0373889",
        ReleaseDate = new DateTime(2007, 7, 11, 0, 0, 0, DateTimeKind.Utc),
        Runtime_minutes = 138,
        Format = MediaFormat.BluRay,
      },
      new Movie
      {
        Title = "Harry Potter and the Half-Blood Prince",
        Director = "David Yates",
        Imdb = "TT0417741",
        ReleaseDate = new DateTime(2009, 7, 15, 0, 0, 0, DateTimeKind.Utc),
        Runtime_minutes = 153,
        Format = MediaFormat.BluRay,
      },
      new Movie
      {
        Title = "Harry Potter and the Deathly Hallows: Part 1",
        Director = "David Yates",
        Imdb = "TT0926084",
        ReleaseDate = new DateTime(2010, 11, 19, 0, 0, 0, DateTimeKind.Utc),
        Runtime_minutes = 146,
        Format = MediaFormat.BluRay,
      },
      new Movie
      {
        Title = "Harry Potter and the Deathly Hallows: Part 2",
        Director = "David Yates",
        Imdb = "TT1201607",
        ReleaseDate = new DateTime(2011, 7, 15, 0, 0, 0, DateTimeKind.Utc),
        Runtime_minutes = 130,
        Format = MediaFormat.BluRay,
      },
    };

    await db.SaveChangesAsync();

    foreach (var seededMovie in movies)
    {
      var exists = await db.Movies.AnyAsync(m =>
        m.Imdb == seededMovie.Imdb && m.Format == seededMovie.Format
      );
      if (!exists)
        db.Movies.Add(seededMovie);
    }

    await db.SaveChangesAsync();

    await AddOwnershipAsync(
      db,
      demoAleksi.Id,
      cleanCodeHardcover.Id,
      "TT0133093",
      MediaFormat.BluRay,
      DateTime.UtcNow
    );
    await AddOwnershipAsync(
      db,
      demoReader.Id,
      cleanCodeEbook.Id,
      "TT0133093",
      MediaFormat.Digital,
      DateTime.UtcNow
    );
    await AddOwnershipAsync(
      db,
      demoReader.Id,
      pragmaticProgrammer.Id,
      null,
      null,
      DateTime.UtcNow
    );

    await db.SaveChangesAsync();
  }

  private static async Task AddOwnershipAsync(
    AppDbContext db,
    int userId,
    int bookId,
    string? imdb,
    MediaFormat? movieFormat,
    DateTime purchaseDate
  )
  {
    if (!await db.UserBooks.AnyAsync(ub => ub.UserId == userId && ub.BookId == bookId))
    {
      db.UserBooks.Add(
        new UserBook
        {
          UserId = userId,
          BookId = bookId,
          PurchaseDate = purchaseDate,
        }
      );
    }

    if (imdb is not null && movieFormat.HasValue)
    {
      var movie = await db.Movies.FirstOrDefaultAsync(m =>
        m.Imdb == imdb && m.Format == movieFormat.Value
      );
      if (
        movie is not null
        && !await db.UserMovies.AnyAsync(um =>
          um.UserId == userId && um.MovieId == movie.Id
        )
      )
      {
        db.UserMovies.Add(
          new UserMovie
          {
            UserId = userId,
            MovieId = movie.Id,
            PurchaseDate = purchaseDate,
          }
        );
      }
    }
  }
}
