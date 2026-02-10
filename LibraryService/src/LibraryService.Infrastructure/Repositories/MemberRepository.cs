// NOTE: repositories are thin data-access layer (DL) components.
using LibraryService.Domain.Entities;
using LibraryService.Domain.Interfaces;
using LibraryService.Infrastructure.Mongo;
using MongoDB.Driver;

namespace LibraryService.Infrastructure.Repositories;

public sealed class MemberRepository : IMemberRepository
{
    private readonly IMongoCollection<Member> _collection;

    public MemberRepository(MongoContext context)
    {
        _collection = context.GetDatabase().GetCollection<Member>("Members");
    }

    public async Task<Member?> GetByIdAsync(string id, CancellationToken ct = default) =>
        await _collection.Find(x => x.Id == id).FirstOrDefaultAsync(ct);

    public async Task<IReadOnlyList<Member>> GetAllAsync(CancellationToken ct = default) =>
        await _collection.Find(_ => true).ToListAsync(ct);

    public async Task<string> CreateAsync(Member member, CancellationToken ct = default)
    {
        await _collection.InsertOneAsync(member, cancellationToken: ct);
        return member.Id;
    }

    public async Task<bool> UpdateAsync(Member member, CancellationToken ct = default)
    {
        var result = await _collection.ReplaceOneAsync(x => x.Id == member.Id, member, cancellationToken: ct);
        return result.ModifiedCount == 1;
    }

    public async Task<bool> DeleteAsync(string id, CancellationToken ct = default)
    {
        var result = await _collection.DeleteOneAsync(x => x.Id == id, ct);
        return result.DeletedCount == 1;
    }
}
