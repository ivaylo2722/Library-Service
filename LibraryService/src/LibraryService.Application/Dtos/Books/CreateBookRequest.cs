namespace LibraryService.Application.Dtos.Books;

public sealed record CreateBookRequest(
    string Title,
    string Author,
    int PublishedYear
);
