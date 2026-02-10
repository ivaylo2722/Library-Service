using LibraryService.Application.Dtos.Loans;

namespace LibraryService.Application.Interfaces;

public interface ILoanBusinessService
{
    Task<LoanRecordResponse> BorrowAsync(BorrowBookRequest request, CancellationToken ct = default);
    Task<bool> ReturnAsync(ReturnBookRequest request, CancellationToken ct = default);
}
