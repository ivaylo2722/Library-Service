namespace LibraryService.Application.Dtos.Loans;

public sealed record BorrowBookRequest(
    string BookId,
    string MemberId
);
