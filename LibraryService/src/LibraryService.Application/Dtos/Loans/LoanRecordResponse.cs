namespace LibraryService.Application.Dtos.Loans;

public sealed record LoanRecordResponse(
    string Id,
    string BookId,
    string MemberId,
    DateTime BorrowedAtUtc,
    DateTime? ReturnedAtUtc
);
