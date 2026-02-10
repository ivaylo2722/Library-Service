// NOTE: repositories are thin data-access layer (DL) components.
using LibraryService.Domain.Entities;
using LibraryService.Domain.Interfaces;
using LibraryService.Infrastructure.Mongo;
using MongoDB.Driver;

namespace LibraryService.Infrastructure.Repositories;

public sealed class LoanRecordRepository : ILoanRecordRepository
{
    private readonly IMongoCollection<LoanRecord> _collection;

    public LoanRecordRepository(MongoContext context)
    {
        _collection = context.GetDatabase().GetCollection<LoanRecord>("LoanRecords");
    }

    public async Task<string> CreateAsync(LoanRecord record, CancellationToken ct = default)
    {
        await _collection.InsertOneAsync(record, cancellationToken: ct);
        return record.Id;
    }

    public async Task<IReadOnlyList<LoanRecord>> GetOpenLoansByMemberAsync(string memberId, CancellationToken ct = default) =>
        await _collection.Find(x => x.MemberId == memberId && x.ReturnedAtUtc == null).ToListAsync(ct);

    public async Task<LoanRecord?> GetOpenLoanByBookAsync(string bookId, CancellationToken ct = default) =>
        await _collection.Find(x => x.BookId == bookId && x.ReturnedAtUtc == null).FirstOrDefaultAsync(ct);

    public async Task<bool> CloseLoanAsync(string loanId, DateTime returnedAtUtc, CancellationToken ct = default)
    {
        var update = Builders<LoanRecord>.Update.Set(x => x.ReturnedAtUtc, returnedAtUtc);
        var result = await _collection.UpdateOneAsync(x => x.Id == loanId, update, cancellationToken: ct);
        return result.ModifiedCount == 1;
    }
}
