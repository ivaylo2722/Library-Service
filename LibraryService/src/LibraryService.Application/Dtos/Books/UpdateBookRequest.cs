namespace LibraryService.Application.Dtos.Books;

public sealed record UpdateBookRequest(
    string Title,
    string Author,
    int PublishedYear
);
