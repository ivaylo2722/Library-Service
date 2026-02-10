using LibraryService.Domain.Entities;

namespace LibraryService.Domain.Interfaces;

public interface ILoanRecordRepository
{
    Task<string> CreateAsync(LoanRecord record, CancellationToken ct = default);
    Task<IReadOnlyList<LoanRecord>> GetOpenLoansByMemberAsync(string memberId, CancellationToken ct = default);
    Task<LoanRecord?> GetOpenLoanByBookAsync(string bookId, CancellationToken ct = default);
    Task<bool> CloseLoanAsync(string loanId, DateTime returnedAtUtc, CancellationToken ct = default);
}
