namespace LibraryService.Application.Dtos.Books;

public sealed record BookResponse(
    string Id,
    string Title,
    string Author,
    int PublishedYear,
    bool IsBorrowed,
    string? BorrowedByMemberId
);
