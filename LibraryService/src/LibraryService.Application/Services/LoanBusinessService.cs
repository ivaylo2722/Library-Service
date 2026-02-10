using LibraryService.Application.Dtos.Loans;
using LibraryService.Application.Interfaces;
using LibraryService.Domain.Entities;
using LibraryService.Domain.Interfaces;
using MapsterMapper;

namespace LibraryService.Application.Services;

/// <summary>
/// Business service with injected interfaces (repositories) from different aggregates.
/// </summary>
public sealed class LoanBusinessService : ILoanBusinessService
{
    private readonly IBookRepository _bookRepository;
    private readonly IMemberRepository _memberRepository;
    private readonly ILoanRecordRepository _loanRepository;
    private readonly IMapper _mapper;

    public LoanBusinessService(
        IBookRepository bookRepository,
        IMemberRepository memberRepository,
        ILoanRecordRepository loanRepository,
        IMapper mapper)
    {
        _bookRepository = bookRepository;
        _memberRepository = memberRepository;
        _loanRepository = loanRepository;
        _mapper = mapper;
    }

    public async Task<LoanRecordResponse> BorrowAsync(BorrowBookRequest request, CancellationToken ct = default)
    {
        var book = await _bookRepository.GetByIdAsync(request.BookId, ct)
                   ?? throw new InvalidOperationException("Book not found.");

        var member = await _memberRepository.GetByIdAsync(request.MemberId, ct)
                     ?? throw new InvalidOperationException("Member not found.");

        if (book.IsBorrowed)
            throw new InvalidOperationException("Book is already borrowed.");

        book.IsBorrowed = true;
        book.BorrowedByMemberId = member.Id;

        var updated = await _bookRepository.UpdateAsync(book, ct);
        if (!updated) throw new InvalidOperationException("Failed to update book state.");

        var record = new LoanRecord
        {
            BookId = book.Id,
            MemberId = member.Id,
            BorrowedAtUtc = DateTime.UtcNow,
            ReturnedAtUtc = null
        };

        var loanId = await _loanRepository.CreateAsync(record, ct);
        record.Id = loanId;

        return _mapper.Map<LoanRecordResponse>(record);
    }

    public async Task<bool> ReturnAsync(ReturnBookRequest request, CancellationToken ct = default)
    {
        var book = await _bookRepository.GetByIdAsync(request.BookId, ct)
                   ?? throw new InvalidOperationException("Book not found.");

        if (!book.IsBorrowed)
            throw new InvalidOperationException("Book is not currently borrowed.");

        var openLoan = await _loanRepository.GetOpenLoanByBookAsync(book.Id, ct)
                      ?? throw new InvalidOperationException("Open loan record not found.");

        book.IsBorrowed = false;
        book.BorrowedByMemberId = null;

        var updated = await _bookRepository.UpdateAsync(book, ct);
        if (!updated) return false;

        return await _loanRepository.CloseLoanAsync(openLoan.Id, DateTime.UtcNow, ct);
    }
}
